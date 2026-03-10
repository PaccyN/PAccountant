-- Check current migrations in database first
SELECT MigrationId, ProductVersion FROM __EFMigrationsHistory ORDER BY MigrationId;

-- Based on the error output, the following migrations exist in the database but not in code:
-- 20260307134132_BudgetIdAdded
-- Run this script to add the missing migration records to the database

-- Uncomment the following after checking which migrations are needed:

-- INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
-- VALUES (N'20260307134132_BudgetIdAdded', N'10.0.0');

PRINT 'Please run the SELECT query first to see your current migrations';

