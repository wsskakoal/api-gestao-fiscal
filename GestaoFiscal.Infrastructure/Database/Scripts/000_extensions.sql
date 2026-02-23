-- 000_extensions.sql
-- Cria extensões necessárias no Postgres (ex: pgcrypto para gen_random_uuid)

CREATE EXTENSION IF NOT EXISTS pgcrypto;
