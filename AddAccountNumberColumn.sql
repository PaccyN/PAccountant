-- Add AccountNumber column to Accounts table (allowing NULL first)
ALTER TABLE Accounts ADD AccountNumber NVARCHAR(MAX) NULL;

-- Update existing accounts with generated account numbers
UPDATE Accounts SET AccountNumber = 'ACC' + RIGHT('00000000' + CAST(CAST(RAND(CHECKSUM(NEWID())) * 10000000 AS INT) + 10000000 AS VARCHAR(8)), 8)
WHERE AccountNumber IS NULL;

-- Now make the column NOT NULL with a default
ALTER TABLE Accounts ALTER COLUMN AccountNumber NVARCHAR(MAX) NOT NULL;

