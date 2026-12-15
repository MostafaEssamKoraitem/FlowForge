-- Run only in a dedicated, empty demo database.
SET XACT_ABORT ON;
IF DB_NAME() <> N'FlowForgeDemo' THROW 50001, 'Incorrect demo database', 1;
BEGIN TRANSACTION;
IF SCHEMA_ID('demo') IS NULL EXEC('CREATE SCHEMA demo');
IF OBJECT_ID('demo.Definitions', 'U') IS NULL
    CREATE TABLE demo.Definitions (Id bigint IDENTITY PRIMARY KEY, Code nvarchar(120) NOT NULL);
IF NOT EXISTS (SELECT 1 FROM demo.Definitions)
    INSERT demo.Definitions (Code) VALUES (N'BUY-01');
COMMIT;
