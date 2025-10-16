-- Create Users table
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100) NOT NULL,
    Email NVARCHAR(100) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    Role NVARCHAR(20) NOT NULL CHECK (Role IN ('Solicitante', 'Aprobador')),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL
);

-- Create TravelRequests table
CREATE TABLE TravelRequests (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    OriginCity NVARCHAR(100) NOT NULL,
    DestinationCity NVARCHAR(100) NOT NULL,
    DepartureDate DATETIME2 NOT NULL,
    ReturnDate DATETIME2 NOT NULL,
    Justification NVARCHAR(500) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pendiente' CHECK (Status IN ('Pendiente', 'Aprobada', 'Rechazada')),
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NULL,
    CONSTRAINT FK_TravelRequests_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT CHK_DifferentCities CHECK (OriginCity != DestinationCity),
    CONSTRAINT CHK_ValidDates CHECK (ReturnDate > DepartureDate)
);

-- Create PasswordResetCodes table
CREATE TABLE PasswordResetCodes (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Code NVARCHAR(10) NOT NULL,
    ExpiresAt DATETIME2 NOT NULL,
    IsUsed BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_PasswordResetCodes_Users FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);

-- Create indexes for better performance
CREATE INDEX IX_TravelRequests_UserId ON TravelRequests(UserId);
CREATE INDEX IX_TravelRequests_Status ON TravelRequests(Status);
CREATE INDEX IX_PasswordResetCodes_UserId ON PasswordResetCodes(UserId);
CREATE INDEX IX_PasswordResetCodes_Code ON PasswordResetCodes(Code);
