import { readFileSync } from "node:fs";
import test from "node:test";
import assert from "node:assert/strict";
import worker, { validateBatch, ValidationError, FEATURE_KEYS, OPTION_KEYS } from "./worker.js";

function validStartupBatch() {
  const batch = validBatch();
  batch.eventCount = 1;
  batch.exports = {
    count: 0,
    successCount: 0,
    failureCount: 0,
    cancelledCount: 0,
    documentCountTotal: 0,
    durationTotalMilliseconds: 0,
    formatCounts: {},
    documentCountBuckets: {},
    durationBuckets: {}
  };
  batch.starts = { count: 1 };
  batch.usage = { featureCounts: {}, optionCounts: {}, optionValueCounts: {} };
  return batch;
}

function validBatch(level = "essential-anonymous") {
  const batch = {
    schemaVersion: 4,
    level,
    eventCount: 20,
    environment: {
      appVersion: "0.8.16",
      inventorVersion: "2027",
      osVersion: "Windows 10-11"
    },
    exports: {
      count: 10,
      successCount: 9,
      failureCount: 1,
      cancelledCount: 0,
      documentCountTotal: 10,
      durationTotalMilliseconds: 10000,
      formatCounts: { Dxf: 10 },
      documentCountBuckets: { "1": 10 },
      durationBuckets: { "<1s": 10 }
    },
    crashes: { count: 0 },
    starts: { count: 0 },
    usage: {
      featureCounts: { ExportSelected: 10 },
      optionCounts: {},
      optionValueCounts: {}
    }
  };
  if (level === "detailed-opt-in") batch.errorCategoryCounts = { Export: 1 };
  return batch;
}

class MockD1 {
  constructor() {
    this.batches = [];
    this.fail = false;
    this.idempotencyKeys = new Set();
  }

  prepare(sql) {
    return {
      bind: (...params) => ({
        sql,
        params,
        first: async () => {
          if (sql.includes("SELECT key_hash FROM telemetry_idempotency") && this.idempotencyKeys.has(params[0])) {
            return { key_hash: params[0] };
          }
          return null;
        }
      })
    };
  }

  async batch(statements) {
    if (this.fail) throw new Error("D1 failure");
    for (const statement of statements) {
      if (statement.sql.includes("INSERT INTO telemetry_idempotency")) {
        if (this.idempotencyKeys.has(statement.params[0])) throw new Error("UNIQUE constraint failed");
        this.idempotencyKeys.add(statement.params[0]);
      }
    }
    this.batches.push(statements);
    return [];
  }
}

function requestFor(body, options = {}) {
  return new Request("https://telemetry.test/v1/batches", {
    method: "POST",
    headers: {
      "content-type": "application/json",
      ...(options.headers || {})
    },
    body: typeof body === "string" ? body : JSON.stringify(body)
  });
}

test("worker allowlists match the C# telemetry enums", () => {
  const readEnum = (relativePath) => {
    const source = readFileSync(new URL(relativePath, import.meta.url), "utf8");
    const body = source.match(/enum\s+\w+\s*\{([\s\S]*?)\}/)[1];
    return body.split(",").map((item) => item.trim().split(/[\s=]/)[0]).filter(Boolean);
  };
  assert.deepEqual([...FEATURE_KEYS], readEnum("../../src/Common/Core/Telemetry/TelemetryFeature.cs"));
  assert.deepEqual([...OPTION_KEYS], readEnum("../../src/Common/Core/Telemetry/TelemetryOption.cs"));
});

test("accepts a valid essential batch and stores aggregates", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(validBatch()), env);

  assert.equal(response.status, 204);
  assert.equal(response.headers.get("cache-control"), "no-store");
  assert.equal(env.DB.batches.length, 1);
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_totals")));
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_formats")));
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_features")));
});

test("accepts a valid essential schema-v4 batch and stores option values", async () => {
  const batch = validBatch();
  batch.usage.optionValueCounts = { "ExportFormat=DXF": 5, "WorkspaceLevel=Advanced": 5 };
  batch.eventCount += 10;
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(batch), env);

  assert.equal(response.status, 204);
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_option_values")));
});

test("rejects unknown option value keys and values", () => {
  const batch = validBatch();
  batch.usage.optionValueCounts = { "ExportFormat=DOCX": 1 };
  batch.eventCount += 1;
  assert.throws(() => validateBatch(batch), /unsupported key or value/);

  batch.usage.optionValueCounts = { "SecretOption=DXF": 1 };
  assert.throws(() => validateBatch(batch), /unsupported key or value/);
});

test("rejects inconsistent option value totals", () => {
  const batch = validBatch();
  batch.usage.optionValueCounts = { "ExportFormat=DXF": 1 };
  assert.throws(() => validateBatch(batch), /does not match/);
});

test("accepts a legacy schema version 3 batch without option value counters", async () => {
  const batch = validBatch();
  batch.schemaVersion = 3;
  delete batch.usage.optionValueCounts;
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(batch), env);
  assert.equal(response.status, 204);
});

test("deduplicates repeated batches with the same idempotency key", async () => {
  const env = { DB: new MockD1() };
  const headers = { "idempotency-key": "11111111-1111-1111-1111-111111111111" };
  const first = await worker.fetch(requestFor(validBatch(), { headers }), env);
  const duplicate = await worker.fetch(requestFor(validBatch(), { headers }), env);

  assert.equal(first.status, 204);
  assert.equal(duplicate.status, 204);
  assert.equal(env.DB.batches.length, 1);
  assert.equal(env.DB.idempotencyKeys.size, 1);
});

test("stores batches with different idempotency keys independently", async () => {
  const env = { DB: new MockD1() };
  const first = await worker.fetch(requestFor(validBatch(), {
    headers: { "idempotency-key": "11111111-1111-1111-1111-111111111111" }
  }), env);
  const second = await worker.fetch(requestFor(validBatch(), {
    headers: { "idempotency-key": "22222222-2222-2222-2222-222222222222" }
  }), env);

  assert.equal(first.status, 204);
  assert.equal(second.status, 204);
  assert.equal(env.DB.batches.length, 2);
  assert.equal(env.DB.idempotencyKeys.size, 2);
});

test("rejects malformed idempotency keys", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(validBatch(), {
    headers: { "idempotency-key": "short" }
  }), env);

  assert.equal(response.status, 400);
  assert.equal(env.DB.batches.length, 0);
});

test("accepts a valid detailed batch and stores error categories", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(validBatch("detailed-opt-in")), env);

  assert.equal(response.status, 204);
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_error_categories")));
});

test("accepts a legacy schema version 1 batch without usage counters", async () => {
  const batch = validBatch();
  batch.schemaVersion = 1;
  batch.eventCount = 10;
  delete batch.usage;
  delete batch.starts;
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(batch), env);
  assert.equal(response.status, 204);
});

test("accepts a legacy schema version 2 batch without startup counters", async () => {
  const batch = validBatch();
  batch.schemaVersion = 2;
  delete batch.starts;
  delete batch.usage.optionValueCounts;
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(batch), env);
  assert.equal(response.status, 204);
});

test("accepts a startup-only batch below the normal minimum and stores starts", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(validStartupBatch()), env);
  assert.equal(response.status, 204);
  assert.ok(env.DB.batches[0].some((statement) => statement.sql.includes("telemetry_starts")));
});

test("rejects a small mixed batch that is not startup-only", () => {
  const batch = validStartupBatch();
  batch.eventCount = 2;
  batch.usage.featureCounts = { ExportSelected: 1 };
  assert.throws(() => validateBatch(batch), /at least 10/);
});

test("rejects inconsistent startup totals", () => {
  const batch = validStartupBatch();
  batch.eventCount = 10;
  assert.throws(() => validateBatch(batch), /does not match/);
});

test("rejects unknown feature and option keys", () => {
  const batch = validBatch();
  batch.usage.featureCounts = { SecretClick: 10 };
  assert.throws(() => validateBatch(batch), /unsupported key/);
  batch.usage.featureCounts = { ExportSelected: 10 };
  batch.usage.optionCounts = { SecretOption: 10 };
  assert.throws(() => validateBatch(batch), /unsupported key/);
});

test("rejects inconsistent usage totals", () => {
  const batch = validBatch();
  batch.eventCount = 10;
  assert.throws(() => validateBatch(batch), /does not match/);
});

test("rejects extra root properties", async () => {
  const batch = validBatch();
  batch.path = "C:\\secret";
  assert.throws(() => validateBatch(batch), ValidationError);
});

test("rejects small aggregate cells", () => {
  const batch = validBatch();
  batch.eventCount = 9;
  assert.throws(() => validateBatch(batch), /at least 10/);
});

test("rejects inconsistent outcome counts", () => {
  const batch = validBatch();
  batch.exports.successCount = 8;
  assert.throws(() => validateBatch(batch), /outcome counts/);
});

test("rejects unsupported format keys", () => {
  const batch = validBatch();
  batch.exports.formatCounts = { DOCX: 10 };
  assert.throws(() => validateBatch(batch), /unsupported key/);
});

test("rejects error categories in essential telemetry", () => {
  const batch = validBatch();
  batch.errorCategoryCounts = { Export: 1 };
  assert.throws(() => validateBatch(batch), /must not contain/);
});

test("rejects non-json content type", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(validBatch(), {
    headers: { "content-type": "text/plain" }
  }), env);
  assert.equal(response.status, 415);
  assert.equal(env.DB.batches.length, 0);
});

test("rejects cookies and authorization headers", async () => {
  const env = { DB: new MockD1() };
  const cookieResponse = await worker.fetch(requestFor(validBatch(), {
    headers: { cookie: "id=secret" }
  }), env);
  const authResponse = await worker.fetch(requestFor(validBatch(), {
    headers: { authorization: "Bearer secret" }
  }), env);
  assert.equal(cookieResponse.status, 400);
  assert.equal(authResponse.status, 400);
  assert.equal(env.DB.batches.length, 0);
});

test("rejects query strings", async () => {
  const env = { DB: new MockD1() };
  const request = new Request("https://telemetry.test/v1/batches?token=secret", {
    method: "POST",
    headers: { "content-type": "application/json" },
    body: JSON.stringify(validBatch())
  });
  const response = await worker.fetch(request, env);
  assert.equal(response.status, 400);
});

test("rejects oversized bodies", async () => {
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor("x".repeat(17 * 1024)), env);
  assert.equal(response.status, 413);
});

test("returns retry-later when storage fails", async () => {
  const env = { DB: new MockD1() };
  env.DB.fail = true;
  const response = await worker.fetch(requestFor(validBatch()), env);
  assert.equal(response.status, 503);
});

test("scheduled retention deletes old aggregate rows", async () => {
  const env = { DB: new MockD1() };
  await worker.scheduled({}, env, {});
  assert.equal(env.DB.batches.length, 1);
  assert.equal(env.DB.batches[0].length, 10);
  assert.ok(env.DB.batches[0].every((statement) => statement.sql.includes("DELETE")));
});
