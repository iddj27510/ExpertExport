const MAX_BODY_BYTES = 16 * 1024;
const MAX_COUNT = 1_000_000_000;
const MAX_DURATION_PER_EXPORT_MS = 24 * 60 * 60 * 1000;
const RETENTION_DAYS = 90;

const FORMAT_KEYS = new Set(["Unknown", "Dxf", "Step", "Pdf", "Stl"]);
const DOCUMENT_BUCKET_KEYS = new Set(["0", "1", "2-5", "6-20", "21-100", "101+"]);
const DURATION_BUCKET_KEYS = new Set(["<1s", "1-10s", "10-60s", "1-5m", ">5m"]);
const ERROR_CATEGORY_KEYS = new Set(["Export", "Verification", "Cancelled", "Other"]);
export const FEATURE_KEYS = new Set([
  "Unknown", "ApplyWorkspace", "OpenExportScope", "ExportSettings", "ImportSettings",
  "CollectDocuments", "UseSmartDocument", "ScanConfiguredFolder", "ExportSelected", "RetryFailed",
  "SkipFailed", "OpenOutputFolder", "PauseExport", "ResumeExport", "CancelExport", "VerifyExports",
  "ExportBomCsv", "ExportBomJson", "OpenExportManifest", "GenerateSummary", "CloseSummary", "CopySummary", "SaveSummary",
  "RefreshNamingPreview", "SavePreset", "DeletePreset", "ApplyPreset", "ToggleBatchReplace",
  "ApplyBatchRename", "UndoBatchRename", "ResetBatchRename", "SelectAll", "SelectNone",
  "ValidateSelection", "CloseApplication", "ResetToDefaults", "OpenQueue", "EnqueueSelected", "PackageQueueOutputs",
  "StartWatch", "StopWatch", "PauseQueue", "ResumeQueue", "CancelQueue", "RetryQueueFailed",
  "RemoveQueueItem", "ClearQueueCompleted", "OpenAutomation", "RefreshHistory", "BackupHistory",
  "RestoreHistory", "SaveHistory", "ExportHistory", "DeleteHistory", "DeleteAllHistory",
  "ApplyLocalSuggestion", "ClearLocalInsights", "AcknowledgeLocalInsightsNotice",
  "DisableLocalInsights", "OpenLogFolder"
]);
export const OPTION_KEYS = new Set([
  "Unknown", "WorkspaceLevel", "SourceMode", "IncludeSubfolders", "IncludeAssemblies",
  "AutoCollect", "OutputLayout", "CollisionMode", "DxfVersion", "ExportFormat",
  "TargetLengthUnit", "ZipCompression", "KeepFlatPattern", "ShowCanonicalThickness",
  "BatchApplyToCandidateNames", "BatchApplyToOutputTemplate", "BatchCaseSensitive",
  "WatchIncludeSubfolders", "QueuePaused", "HistoryEnabled", "LocalInsightsEnabled",
  "LoggingEnabled", "LogLevel", "Language"
]);
const USAGE_KEYS = new Set(["featureCounts", "optionCounts"]);
const ROOT_REQUIRED = new Set([
  "schemaVersion",
  "level",
  "eventCount",
  "environment",
  "exports",
  "crashes"
]);
const ROOT_OPTIONAL = new Set(["errorCategoryCounts", "usage"]);
const ENVIRONMENT_KEYS = new Set(["appVersion", "inventorVersion", "osVersion"]);
const EXPORT_KEYS = new Set([
  "count",
  "successCount",
  "failureCount",
  "cancelledCount",
  "documentCountTotal",
  "durationTotalMilliseconds",
  "formatCounts",
  "documentCountBuckets",
  "durationBuckets"
]);

export class ValidationError extends Error {}

function isPlainObject(value) {
  return value !== null && typeof value === "object" && !Array.isArray(value);
}

function hasExactKeys(value, required, optional = new Set()) {
  if (!isPlainObject(value)) return false;
  const keys = Object.keys(value);
  if (keys.some((key) => !required.has(key) && !optional.has(key))) return false;
  return [...required].every((key) => Object.prototype.hasOwnProperty.call(value, key));
}

function isCount(value) {
  return Number.isSafeInteger(value) && value >= 0 && value <= MAX_COUNT;
}

function isPositiveCount(value) {
  return Number.isSafeInteger(value) && value > 0 && value <= MAX_COUNT;
}

function isSafeTotal(value) {
  return Number.isSafeInteger(value) && value >= 0;
}

function isCoarseVersion(value) {
  return typeof value === "string" &&
    value.length > 0 &&
    value.length <= 64 &&
    /^[A-Za-z0-9 ._()\-]+$/.test(value);
}

function validateCountMap(value, allowedKeys, label) {
  if (!isPlainObject(value)) throw new ValidationError(`${label} must be an object.`);
  let total = 0;
  for (const [key, count] of Object.entries(value)) {
    if (!allowedKeys.has(key) || !isPositiveCount(count)) {
      throw new ValidationError(`${label} contains an unsupported key or value.`);
    }
    total += count;
  }
  return total;
}

export function validateBatch(batch) {
  if (!hasExactKeys(batch, ROOT_REQUIRED, ROOT_OPTIONAL)) {
    throw new ValidationError("Root schema is invalid.");
  }
  if (batch.schemaVersion !== 1 && batch.schemaVersion !== 2) {
    throw new ValidationError("Unsupported schema version.");
  }
  if (batch.schemaVersion === 1 && Object.prototype.hasOwnProperty.call(batch, "usage")) {
    throw new ValidationError("Schema version 1 must not contain usage counters.");
  }
  if (batch.schemaVersion === 2 && !Object.prototype.hasOwnProperty.call(batch, "usage")) {
    throw new ValidationError("Schema version 2 is missing usage counters.");
  }
  if (batch.level !== "essential-anonymous" && batch.level !== "detailed-opt-in") {
    throw new ValidationError("Unsupported telemetry level.");
  }
  if (!isCount(batch.eventCount) || batch.eventCount < 10) {
    throw new ValidationError("eventCount must be at least 10.");
  }
  if (!hasExactKeys(batch.environment, ENVIRONMENT_KEYS)) {
    throw new ValidationError("Environment schema is invalid.");
  }
  for (const key of ENVIRONMENT_KEYS) {
    if (!isCoarseVersion(batch.environment[key])) {
      throw new ValidationError("Environment version is invalid.");
    }
  }
  if (!hasExactKeys(batch.exports, EXPORT_KEYS)) {
    throw new ValidationError("Exports schema is invalid.");
  }

  const exports = batch.exports;
  for (const key of [
    "count",
    "successCount",
    "failureCount",
    "cancelledCount"
  ]) {
    if (!isCount(exports[key])) throw new ValidationError(`Exports.${key} is invalid.`);
  }
  if (!isSafeTotal(exports.documentCountTotal) || !isSafeTotal(exports.durationTotalMilliseconds)) {
    throw new ValidationError("Export totals are invalid.");
  }
  if (exports.successCount + exports.failureCount + exports.cancelledCount !== exports.count) {
    throw new ValidationError("Export outcome counts do not match export count.");
  }
  if (exports.count > 0 && exports.durationTotalMilliseconds / exports.count > MAX_DURATION_PER_EXPORT_MS) {
    throw new ValidationError("Export duration is outside the allowed range.");
  }

  const formatTotal = validateCountMap(exports.formatCounts, FORMAT_KEYS, "formatCounts");
  const documentTotal = validateCountMap(exports.documentCountBuckets, DOCUMENT_BUCKET_KEYS, "documentCountBuckets");
  const durationTotal = validateCountMap(exports.durationBuckets, DURATION_BUCKET_KEYS, "durationBuckets");
  if (formatTotal !== exports.count || documentTotal !== exports.count || durationTotal !== exports.count) {
    throw new ValidationError("Export bucket totals do not match export count.");
  }

  if (!hasExactKeys(batch.crashes, new Set(["count"])) || !isCount(batch.crashes.count)) {
    throw new ValidationError("Crashes schema is invalid.");
  }
  let usageTotal = 0;
  if (batch.schemaVersion === 2) {
    if (!hasExactKeys(batch.usage, USAGE_KEYS)) {
      throw new ValidationError("Usage schema is invalid.");
    }
    usageTotal += validateCountMap(batch.usage.featureCounts, FEATURE_KEYS, "featureCounts");
    usageTotal += validateCountMap(batch.usage.optionCounts, OPTION_KEYS, "optionCounts");
  }

  if (batch.eventCount !== exports.count + batch.crashes.count + usageTotal) {
    throw new ValidationError("eventCount does not match exports, crashes and usage.");
  }

  if (batch.level === "essential-anonymous") {
    if (Object.prototype.hasOwnProperty.call(batch, "errorCategoryCounts")) {
      throw new ValidationError("Essential telemetry must not contain error categories.");
    }
  } else {
    if (!hasExactKeys(batch, ROOT_REQUIRED, new Set(["errorCategoryCounts", "usage"])) ||
        !Object.prototype.hasOwnProperty.call(batch, "errorCategoryCounts")) {
      throw new ValidationError("Detailed telemetry must contain errorCategoryCounts.");
    }
    validateCountMap(batch.errorCategoryCounts, ERROR_CATEGORY_KEYS, "errorCategoryCounts");
  }

  return batch;
}

function jsonResponse(status, body = null) {
  const headers = {
    "Cache-Control": "no-store",
    "X-Content-Type-Options": "nosniff",
    "Content-Security-Policy": "default-src 'none'"
  };
  if (status === 405) headers.Allow = "POST";
  return new Response(body, { status, headers });
}

async function storeBatch(env, batch) {
  const day = new Date().toISOString().slice(0, 10);
  const appVersion = batch.environment.appVersion;
  const inventorVersion = batch.environment.inventorVersion;
  const osVersion = batch.environment.osVersion;
  const statements = [env.DB.prepare(`INSERT INTO telemetry_totals
(day, app_version, inventor_version, os_version, event_count, export_count, success_count, failure_count, cancelled_count, crash_count, document_count_total, duration_total_ms)
VALUES (?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version) DO UPDATE SET
event_count = event_count + excluded.event_count,
export_count = export_count + excluded.export_count,
success_count = success_count + excluded.success_count,
failure_count = failure_count + excluded.failure_count,
cancelled_count = cancelled_count + excluded.cancelled_count,
crash_count = crash_count + excluded.crash_count,
document_count_total = document_count_total + excluded.document_count_total,
duration_total_ms = duration_total_ms + excluded.duration_total_ms;`).bind(
      day, appVersion, inventorVersion, osVersion,
      batch.eventCount,
      batch.exports.count,
      batch.exports.successCount,
      batch.exports.failureCount,
      batch.exports.cancelledCount,
      batch.crashes.count,
      batch.exports.documentCountTotal,
      batch.exports.durationTotalMilliseconds
    )];

  for (const [format, count] of Object.entries(batch.exports.formatCounts)) {
    statements.push(env.DB.prepare(`INSERT INTO telemetry_formats (day, app_version, inventor_version, os_version, format, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, format) DO UPDATE SET count = count + excluded.count;`).bind(
      day, appVersion, inventorVersion, osVersion, format, count
    ));
  }
  for (const [bucket, count] of Object.entries(batch.exports.documentCountBuckets)) {
    statements.push(env.DB.prepare(`INSERT INTO telemetry_document_buckets (day, app_version, inventor_version, os_version, bucket, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, bucket) DO UPDATE SET count = count + excluded.count;`).bind(
      day, appVersion, inventorVersion, osVersion, bucket, count
    ));
  }
  for (const [bucket, count] of Object.entries(batch.exports.durationBuckets)) {
    statements.push(env.DB.prepare(`INSERT INTO telemetry_duration_buckets (day, app_version, inventor_version, os_version, bucket, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, bucket) DO UPDATE SET count = count + excluded.count;`).bind(
      day, appVersion, inventorVersion, osVersion, bucket, count
    ));
  }
  if (batch.level === "detailed-opt-in") {
    for (const [category, count] of Object.entries(batch.errorCategoryCounts)) {
      statements.push(env.DB.prepare(`INSERT INTO telemetry_error_categories (day, app_version, inventor_version, os_version, category, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, category) DO UPDATE SET count = count + excluded.count;`).bind(
        day, appVersion, inventorVersion, osVersion, category, count
      ));
    }
  }
  if (batch.schemaVersion === 2) {
    for (const [feature, count] of Object.entries(batch.usage.featureCounts)) {
      statements.push(env.DB.prepare(`INSERT INTO telemetry_features (day, app_version, inventor_version, os_version, feature, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, feature) DO UPDATE SET count = count + excluded.count;`).bind(
        day, appVersion, inventorVersion, osVersion, feature, count
      ));
    }
    for (const [option, count] of Object.entries(batch.usage.optionCounts)) {
      statements.push(env.DB.prepare(`INSERT INTO telemetry_options (day, app_version, inventor_version, os_version, option_name, count)
VALUES (?, ?, ?, ?, ?, ?)
ON CONFLICT(day, app_version, inventor_version, os_version, option_name) DO UPDATE SET count = count + excluded.count;`).bind(
        day, appVersion, inventorVersion, osVersion, option, count
      ));
    }
  }

  await env.DB.batch(statements);
}

export default {
  async fetch(request, env) {
    const url = new URL(request.url);
    if (url.pathname !== "/v1/batches") return jsonResponse(404);
    if (request.method !== "POST") return jsonResponse(405);
    if (url.search) return jsonResponse(400);
    if (request.headers.has("cookie") || request.headers.has("authorization")) return jsonResponse(400);
    const contentType = (request.headers.get("content-type") || "").split(";", 1)[0].trim().toLowerCase();
    if (contentType !== "application/json") return jsonResponse(415);
    const contentLength = Number(request.headers.get("content-length") || "0");
    if (Number.isFinite(contentLength) && contentLength > MAX_BODY_BYTES) return jsonResponse(413);

    let batch;
    try {
      const text = await request.text();
      if (new TextEncoder().encode(text).byteLength > MAX_BODY_BYTES) return jsonResponse(413);
      batch = validateBatch(JSON.parse(text));
    } catch (error) {
      if (error instanceof ValidationError || error instanceof SyntaxError) return jsonResponse(400);
      return jsonResponse(400);
    }

    try {
      await storeBatch(env, batch);
      return jsonResponse(204);
    } catch {
      return jsonResponse(503);
    }
  },

  async scheduled(event, env) {
    const cutoff = new Date(Date.now() - RETENTION_DAYS * 24 * 60 * 60 * 1000).toISOString().slice(0, 10);
    await env.DB.batch([
      env.DB.prepare("DELETE FROM telemetry_totals WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_formats WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_document_buckets WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_duration_buckets WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_error_categories WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_features WHERE day < ?;").bind(cutoff),
      env.DB.prepare("DELETE FROM telemetry_options WHERE day < ?;").bind(cutoff)
    ]);
  }
};
