-- 001_create_tables.sql

CREATE TABLE IF NOT EXISTS Roles (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name text NOT NULL,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS Users (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name text NOT NULL UNIQUE,
    Email text NOT NULL UNIQUE,
    IsActive boolean NOT NULL DEFAULT true,
    PasswordHash text NOT NULL,
    RoleId uuid REFERENCES Roles(Id),
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS Companies (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    Name text NOT NULL,
    Cnpj text NULL,
    IsActive boolean NOT NULL DEFAULT true,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS Licenses (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CompanyId uuid REFERENCES Companies(Id),
    Key text NOT NULL,
    IsActive boolean NOT NULL DEFAULT true,
    ExpiryDate timestamptz NULL,
    CreatedAt timestamptz NOT NULL DEFAULT now()
);

CREATE TABLE IF NOT EXISTS FiscalEntries (
    Id uuid PRIMARY KEY DEFAULT gen_random_uuid(),
    CompanyId uuid REFERENCES Companies(Id),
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