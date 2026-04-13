CREATE TABLE IF NOT EXISTS "Company" (
    "Id" uuid PRIMARY KEY,
    "Name" character varying(255) NOT NULL,
    "Logo" character varying(500) NOT NULL,
    "Email" character varying(255) NOT NULL,
    "Phone" character varying(50) NOT NULL,
    "Floor" character varying(50) NOT NULL,
    "Info" character varying(2000) NOT NULL,
    "Map" character varying(500) NOT NULL
);

CREATE TABLE IF NOT EXISTS "Admin" (
    "Id" uuid PRIMARY KEY,
    "Name" character varying(255) NOT NULL,
    "PasswordHash" character varying(255) NOT NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS "IX_Admin_Name" ON "Admin" ("Name");
