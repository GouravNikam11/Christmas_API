-- Add ContactNumber column to Mandals table
-- This script adds a nullable nvarchar(50) ContactNumber field to the Mandals table

USE [YourDatabaseName]; -- Replace with your actual database name
GO

-- Add ContactNumber column
ALTER TABLE [dbo].[Mandals] 
ADD [ContactNumber] NVARCHAR(50) NULL;
GO

-- Verify the column was added
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Mandals' AND COLUMN_NAME = 'ContactNumber';
GO

PRINT 'ContactNumber column has been successfully added to Mandals table.'; 