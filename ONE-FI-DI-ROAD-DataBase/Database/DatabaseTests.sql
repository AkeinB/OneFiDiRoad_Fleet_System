-- Read-only schema verification; SQL Server 2022
USE [ONE_FI_DI_ROAD_DB];
GO
SELECT (SELECT COUNT(*) FROM sys.tables WHERE schema_id=SCHEMA_ID('dbo')) AS TablesExpected10,
       (SELECT COUNT(*) FROM sys.key_constraints WHERE [type]='PK' AND schema_id=SCHEMA_ID('dbo')) AS PrimaryKeysExpected10,
       (SELECT COUNT(*) FROM sys.foreign_keys WHERE schema_id=SCHEMA_ID('dbo')) AS ForeignKeysExpected13,
       (SELECT COUNT(*) FROM sys.indexes i JOIN sys.tables t ON i.object_id=t.object_id WHERE i.is_unique=1 AND i.is_primary_key=0 AND t.schema_id=SCHEMA_ID('dbo')) AS UniqueIndexesExpected8,
       (SELECT COUNT(*) FROM sys.check_constraints WHERE schema_id=SCHEMA_ID('dbo')) AS CheckConstraintsExpected18;
GO
SELECT 'Disabled or untrusted FK' AS Issue, name AS ConstraintName FROM sys.foreign_keys WHERE is_disabled=1 OR is_not_trusted=1
UNION ALL
SELECT 'Disabled or untrusted CHECK', name FROM sys.check_constraints WHERE is_disabled=1 OR is_not_trusted=1;
GO
SELECT t.name AS TableName, p.rows AS ApproxRows FROM sys.tables t
JOIN sys.partitions p ON t.object_id=p.object_id AND p.index_id IN (0,1)
WHERE t.schema_id=SCHEMA_ID('dbo') ORDER BY t.name;
GO
