IF DB_ID('StudyMateDB') IS NULL CREATE DATABASE StudyMateDB;
GO
USE StudyMateDB;
GO
CREATE TABLE Decks (
    DeckId INT IDENTITY PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL UNIQUE,
    Category NVARCHAR(50) NOT NULL,
    Description NVARCHAR(500) NOT NULL DEFAULT N''
);
CREATE TABLE Cards (
    CardId INT IDENTITY PRIMARY KEY,
    DeckId INT NOT NULL REFERENCES Decks(DeckId) ON DELETE CASCADE,
    Front NVARCHAR(500) NOT NULL,
    Back NVARCHAR(500) NOT NULL,
    IsLearned BIT NOT NULL DEFAULT 0
);
CREATE TABLE StudyLogs (
    LogId INT IDENTITY PRIMARY KEY,
    CardId INT NOT NULL REFERENCES Cards(CardId) ON DELETE CASCADE,
    Mode NVARCHAR(30) NOT NULL,
    IsCorrect BIT NOT NULL,
    StudiedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO
INSERT INTO Decks (Name, Category) VALUES (N'Hệ điều hành', N'CNTT');
DECLARE @id INT = SCOPE_IDENTITY();
INSERT INTO Cards (DeckId, Front, Back) VALUES
 (@id, N'Deadlock', N'Tắc nghẽn'), (@id, N'Semaphore', N'Cờ hiệu đồng bộ'),
 (@id, N'Process', N'Tiến trình'), (@id, N'Thread', N'Tiểu trình');
