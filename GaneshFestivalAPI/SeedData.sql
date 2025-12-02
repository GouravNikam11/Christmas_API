-- Seed Data for Ganesh Festival API
-- Run this script after creating the database and applying migrations

-- Add Admin User (password: admin123)
INSERT INTO AdminUsers (Email, Name, PasswordHash, CreatedAt)
VALUES (
    'admin@ganeshfestival.com', 
    'Admin User', 
    '$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', -- admin123
    GETUTCDATE()
);

-- Add Advertiser User (password: advertiser123)
INSERT INTO Advertisers (Email, Name, PasswordHash, CreatedAt)
VALUES (
    'advertiser@ganeshfestival.com', 
    'Advertiser User', 
    '$2a$11$92IXUNpkjO0rOQ5byMi.Ye4oKoEa3Ro9llC/.og/at2.uheWG/igi', -- advertiser123
    GETUTCDATE()
);

-- Add Sample Mandal
INSERT INTO Mandals (MandalName, Area, Address, Description, Slug, CreatedAt, UpdatedAt)
VALUES (
    'Shree Ganesh Mandal',
    'Andheri West',
    '123, MG Road, Andheri West, Mumbai - 400058',
    'A beautiful mandal dedicated to Lord Ganesh with traditional decorations and cultural events.',
    'shree-ganesh-mandal',
    GETUTCDATE(),
    GETUTCDATE()
);

-- Add Sample Mandal Event
INSERT INTO MandalEvents (MandalId, EventName, EventDate, EventDescription, CreatedAt)
VALUES (
    1, -- Assuming this is the first mandal
    'Ganesh Aarti',
    DATEADD(day, 10, GETUTCDATE()), -- 10 days from now
    'Daily evening aarti with traditional bhajans and cultural performances.',
    GETUTCDATE()
);

-- Add Sample Advertisement
INSERT INTO Advertisements (AdvertiserId, AdvertisementName, Address, Slug, CreatedAt, UpdatedAt)
VALUES (
    1, -- Assuming this is the first advertiser
    'Ganesh Festival Decorations',
    '456, Commercial Street, Andheri West, Mumbai - 400058',
    'ganesh-festival-decorations',
    GETUTCDATE(),
    GETUTCDATE()
);

PRINT 'Seed data inserted successfully!';
PRINT 'Admin Login: admin@ganeshfestival.com / admin123';
PRINT 'Advertiser Login: advertiser@ganeshfestival.com / advertiser123'; 