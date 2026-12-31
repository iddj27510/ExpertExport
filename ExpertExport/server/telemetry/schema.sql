CREATE TABLE IF NOT EXISTS telemetry_totals (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    event_count INTEGER NOT NULL,
    export_count INTEGER NOT NULL,
    success_count INTEGER NOT NULL,
    failure_count INTEGER NOT NULL,
    cancelled_count INTEGER NOT NULL,
    crash_count INTEGER NOT NULL,
    document_count_total INTEGER NOT NULL,
    duration_total_ms INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version)
);

CREATE TABLE IF NOT EXISTS telemetry_formats (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    format TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, format)
);

CREATE TABLE IF NOT EXISTS telemetry_document_buckets (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    bucket TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, bucket)
);

CREATE TABLE IF NOT EXISTS telemetry_duration_buckets (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    bucket TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, bucket)
);

CREATE TABLE IF NOT EXISTS telemetry_error_categories (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    category TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, category)
);

CREATE TABLE IF NOT EXISTS telemetry_features (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    feature TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, feature)
);

CREATE TABLE IF NOT EXISTS telemetry_options (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    option_name TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, option_name)
);

CREATE INDEX IF NOT EXISTS ix_telemetry_totals_day ON telemetry_totals(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_formats_day ON telemetry_formats(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_document_buckets_day ON telemetry_document_buckets(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_duration_buckets_day ON telemetry_duration_buckets(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_error_categories_day ON telemetry_error_categories(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_features_day ON telemetry_features(day);
CREATE INDEX IF NOT EXISTS ix_telemetry_options_day ON telemetry_options(day);
CREATE TABLE IF NOT EXISTS telemetry_option_values (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    option_name TEXT NOT NULL,
    option_value TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version, option_name, option_value)
);

CREATE INDEX IF NOT EXISTS ix_telemetry_option_values_day ON telemetry_option_values(day);

CREATE TABLE IF NOT EXISTS telemetry_starts (
    day TEXT NOT NULL,
    app_version TEXT NOT NULL,
    inventor_version TEXT NOT NULL,
    os_version TEXT NOT NULL,
    count INTEGER NOT NULL,
    PRIMARY KEY (day, app_version, inventor_version, os_version)
);

CREATE INDEX IF NOT EXISTS ix_telemetry_starts_day ON telemetry_starts(day);

CREATE TABLE IF NOT EXISTS telemetry_idempotency (
    key_hash TEXT PRIMARY KEY,
    created_day TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_telemetry_idempotency_created_day
    ON telemetry_idempotency(created_day);
