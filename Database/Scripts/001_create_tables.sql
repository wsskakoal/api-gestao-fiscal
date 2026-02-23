-- 001_create_tables.sql
-- Cria as tabelas basicas para a aplicação

CREATE TABLE IF NOT EXISTS Role (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name text NOT NULL,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS Users (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Username text NOT NULL UNIQUE,
    PasswordHash text NOT NULL,
    RoleId uuid REFERENCES Role(Id),
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS Company (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name text NOT NULL,
    Cnpj text NULL,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS License (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CompanyId uuid REFERENCES Company(Id),
    Key text NOT NULL,
    ExpiresAt timestamptz NULL,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS FiscalEntries (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CompanyId uuid REFERENCES Company(Id),
    Month integer NOT NULL,
    Year integer NOT NULL,
    SendForm text DEFAULT 'Nenhum',
    ReceiptReason text DEFAULT 'Nenhum',
    OpenBank text DEFAULT 'Nenhum',
    Extract text DEFAULT 'Nenhum',
    Expenses text DEFAULT 'Nenhum',
    AccountingMovement text DEFAULT 'Nenhum',
    Status text DEFAULT 'Nenhum',
    LastUpdated timestamptz NOT NULL DEFAULT now()
);
