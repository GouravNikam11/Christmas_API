-- Add IsHomeGanesh column to Mandals table
-- This script adds a new boolean column with default value false

USE GaneshFestivalDB;
GO

-- Check if column already exists
IF NOT EXISTS (SELECT * FROM INFORMATION_SCHEMA.COLUMNS 
               WHERE TABLE_NAME = 'Mandals' AND COLUMN_NAME = 'IsHomeGanesh')
BEGIN
    -- Add the new column
    ALTER TABLE Mandals 
    ADD IsHomeGanesh BIT NOT NULL DEFAULT 0;
    
    PRINT 'IsHomeGanesh column added successfully to Mandals table';
END
ELSE
BEGIN
    PRINT 'IsHomeGanesh column already exists in Mandals table';
END
GO

-- Verify the column was added
SELECT COLUMN_NAME, DATA_TYPE, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS 
WHERE TABLE_NAME = 'Mandals' AND COLUMN_NAME = 'IsHomeGanesh';
GO 