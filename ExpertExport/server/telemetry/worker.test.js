import { readFileSync } from "node:fs";
import test from "node:test";
import assert from "node:assert/strict";
import worker, { validateBatch, ValidationError, FEATURE_KEYS, OPTION_KEYS } from "./worker.js";

function validBatch(level = "essential-anonymous") {
  const batch = {
    schemaVersion: 2,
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
    usage: {
      featureCounts: { ExportSelected: 10 },
      optionCounts: {}
    }
  };
  if (level === "detailed-opt-in") batch.errorCategoryCounts = { Export: 1 };
  return batch;
}

class MockD1 {
  constructor() {
    this.batches = [];
    this.fail = false;
  }

  prepare(sql) {
    return {
      bind: (...params) => ({ sql, params })
    };
  }

  async batch(statements) {
    if (this.fail) throw new Error("D1 failure");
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
  const env = { DB: new MockD1() };
  const response = await worker.fetch(requestFor(batch), env);
  assert.equal(response.status, 204);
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
  assert.equal(env.DB.batches[0].length, 7);
  assert.ok(env.DB.batches[0].every((statement) => statement.sql.includes("DELETE")));
});
