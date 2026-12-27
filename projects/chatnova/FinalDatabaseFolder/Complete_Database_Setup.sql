-- ================================================================
-- FINAL DATABASE SETUP SCRIPT
-- Contains the complete, flattened schema for the project.
-- All added features are included directly within table creations.

-- ================================================================

CREATE DATABASE newChatNovaDB;
GO

USE newChatNovaDB;
GO

-- ==========================================
-- 1. IUSERS
-- ==========================================
CREATE TABLE IUsers (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PhoneNumber NVARCHAR(20) UNIQUE,
    Email NVARCHAR(100) UNIQUE,
    PasswordHash NVARCHAR(255) NOT NULL,
    IsActive BIT DEFAULT 1,
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    -- Feature additions:
    ProfilePicture VARBINARY(MAX) NULL,
    ProfilePicturePath NVARCHAR(500) NULL,
    Bio NVARCHAR(150) NULL,
    ThemePreference NVARCHAR(10) NOT NULL DEFAULT 'Dark',
    LastSeen DATETIME NULL
);
GO

-- ==========================================
-- 2. CHATS
-- ==========================================
CREATE TABLE Chats (
    ChatId INT IDENTITY(1,1) PRIMARY KEY,
    ChatType NVARCHAR(20) NOT NULL, -- 'Private' or 'Group'
    CreatedAt DATETIME DEFAULT GETDATE(),
    
    -- Feature additions:
    LastMessagePreview NVARCHAR(100) NULL,
    LastMessageAt DATETIME NULL,
    LastMessageType NVARCHAR(20) NULL
);
GO

-- ==========================================
-- 3. CHAT PARTICIPANTS
-- ==========================================
CREATE TABLE ChatParticipants (
    ChatParticipantId INT IDENTITY(1,1) PRIMARY KEY,
    ChatId INT NOT NULL,
    UserId INT NOT NULL,
    JoinedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ChatId) REFERENCES Chats(ChatId),
    FOREIGN KEY (UserId) REFERENCES IUsers(UserId),

    CONSTRAINT UQ_Chat_User UNIQUE (ChatId, UserId)
);
GO

-- ==========================================
-- 4. IMESSAGES
-- ==========================================
CREATE TABLE IMessages (
    MessageId INT IDENTITY(1,1) PRIMARY KEY,
    ChatId INT NOT NULL,
    SenderId INT NOT NULL,
    MessageText NVARCHAR(MAX) NULL,
    SentAt DATETIME DEFAULT GETDATE(),
    EditedAt DATETIME NULL,
    IsDeleted BIT DEFAULT 0,
    
    -- Feature additions:
    MessageType NVARCHAR(20) NOT NULL DEFAULT 'Text',
    ImagePath NVARCHAR(500) NULL,
    VoicePath NVARCHAR(500) NULL,
    ReplyToMessageId INT NULL,

    FOREIGN KEY (ChatId) REFERENCES Chats(ChatId),
    FOREIGN KEY (SenderId) REFERENCES IUsers(UserId),
    CONSTRAINT FK_IMessages_Reply FOREIGN KEY (ReplyToMessageId) REFERENCES IMessages(MessageId) ON DELETE NO ACTION
);
GO

CREATE INDEX IX_IMessages_Type ON IMessages (ChatId, MessageType, SentAt DESC) INCLUDE (SenderId, IsDeleted);
CREATE INDEX IX_IMessages_Search ON IMessages(ChatId, SentAt DESC) INCLUDE (MessageText, SenderId);
GO

-- ==========================================
-- 5. IMESSAGE STATUS
-- ==========================================
CREATE TABLE IMessageStatus (
    MessageStatusId INT IDENTITY(1,1) PRIMARY KEY,
    MessageId INT NOT NULL,
    UserId INT NOT NULL,
    Status NVARCHAR(20) NOT NULL, -- Sent / Delivered / Seen

    UpdatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MessageId) REFERENCES IMessages(MessageId),
    FOREIGN KEY (UserId) REFERENCES IUsers(UserId),

    CONSTRAINT UQ_Message_User UNIQUE (MessageId, UserId)
);
GO

-- ==========================================
-- 6. NOTIFICATIONS
-- ==========================================
CREATE TABLE Notifications (
    NotificationId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    Title NVARCHAR(100),
    Message NVARCHAR(255),
    IsRead BIT DEFAULT 0,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserId) REFERENCES IUsers(UserId)
);
GO

-- ==========================================
-- 7. CONTACTS
-- ==========================================
CREATE TABLE Contacts (
    ContactId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    ContactUserId INT NOT NULL,
    NickName NVARCHAR(50) NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserId) REFERENCES IUsers(UserId),
    FOREIGN KEY (ContactUserId) REFERENCES IUsers(UserId),

    CONSTRAINT UQ_User_Contact UNIQUE (UserId, ContactUserId)
);
GO

-- ==========================================
-- 8. BLOCKED CONTACTS
-- ==========================================
CREATE TABLE BlockedContacts (
    BlockId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    BlockedUserId INT NOT NULL,
    BlockedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (UserId) REFERENCES IUsers(UserId),
    FOREIGN KEY (BlockedUserId) REFERENCES IUsers(UserId),

    CONSTRAINT UQ_Block UNIQUE (UserId, BlockedUserId)
);
GO

-- ==========================================
-- 9. GROUPS
-- ==========================================
CREATE TABLE Groups (
    GroupId INT IDENTITY(1,1) PRIMARY KEY,
    ChatId INT NOT NULL,
    GroupName NVARCHAR(100) NOT NULL,
    GroupDescription NVARCHAR(255) NULL,
    CreatedBy INT NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (ChatId) REFERENCES Chats(ChatId),
    FOREIGN KEY (CreatedBy) REFERENCES IUsers(UserId)
);
GO

-- ==========================================
-- 10. MESSAGE REACTIONS
-- ==========================================
CREATE TABLE MessageReactions (
    ReactionId INT IDENTITY(1,1) PRIMARY KEY,
    MessageId INT NOT NULL,
    UserId INT NOT NULL,
    ReactionType NVARCHAR(20) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MessageId) REFERENCES IMessages(MessageId),
    FOREIGN KEY (UserId) REFERENCES IUsers(UserId),

    CONSTRAINT UQ_Message_User_Reaction UNIQUE (MessageId, UserId)
);
GO

-- ==========================================
-- 11. IPINNED MESSAGES
-- ==========================================
CREATE TABLE IPinnedMessages (
    PinnedId       INT IDENTITY(1,1) PRIMARY KEY,
    ChatId         INT NOT NULL,           
    MessageId      INT NOT NULL,           
    PinnedBy       INT NOT NULL,           
    PinnedAt       DATETIME NOT NULL DEFAULT GETDATE(),

    CONSTRAINT FK_IPinned_Chat    FOREIGN KEY (ChatId)    REFERENCES Chats(ChatId),
    CONSTRAINT FK_IPinned_Message FOREIGN KEY (MessageId) REFERENCES IMessages(MessageId) ON DELETE CASCADE,
    CONSTRAINT FK_IPinned_User    FOREIGN KEY (PinnedBy)  REFERENCES IUsers(UserId),
    CONSTRAINT UQ_Pinned          UNIQUE (ChatId, MessageId)
);
GO

CREATE INDEX IX_IPinned_Chat ON IPinnedMessages(ChatId);
GO

-- ==========================================
-- 12. IUSER NOTES
-- ==========================================
CREATE TABLE IUserNotes (
    NoteId    INT IDENTITY(1,1) PRIMARY KEY,
    UserId    INT NOT NULL,
    NoteText  NVARCHAR(60) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    ExpiresAt AS DATEADD(HOUR, 24, CreatedAt) PERSISTED,

    CONSTRAINT FK_IUserNotes_User FOREIGN KEY (UserId) REFERENCES IUsers(UserId) ON DELETE CASCADE
);
GO

CREATE INDEX IX_IUserNotes_Expiry ON IUserNotes(UserId, ExpiresAt);
CREATE INDEX IX_UserNotes_ExpiresAt ON IUserNotes(ExpiresAt);
GO

-- ==========================================
-- 13. IUSER NOTE LIKES
-- ==========================================
CREATE TABLE IUserNoteLikes (
    LikeId    INT IDENTITY(1,1) PRIMARY KEY,
    NoteId    INT NOT NULL,
    LikedBy   INT NOT NULL,
    LikedAt   DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_NoteLike_Note FOREIGN KEY (NoteId)  REFERENCES IUserNotes(NoteId) ON DELETE CASCADE,
    CONSTRAINT FK_NoteLike_User FOREIGN KEY (LikedBy) REFERENCES IUsers(UserId),
    CONSTRAINT UQ_NoteLike      UNIQUE (NoteId, LikedBy)
);
GO

CREATE INDEX IX_IUserNoteLikes_Note ON IUserNoteLikes(NoteId);
GO

-- ==========================================
-- 14. MESSAGE AUDIT LOG
-- ==========================================
CREATE TABLE MessageAuditLog (
    LogId      INT IDENTITY(1,1) PRIMARY KEY,
    MessageId  INT NOT NULL,
    ChangedBy  INT NOT NULL,
    ChangeType NVARCHAR(10) NOT NULL,
    OldText    NVARCHAR(MAX) NULL,
    ChangedAt  DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- ==========================================
-- 15. VIEWS
-- ==========================================
CREATE OR ALTER VIEW vw_UnreadCounts AS
SELECT
    cp.UserId,
    m.ChatId,
    COUNT(m.MessageId) AS UnreadCount
FROM IMessages m
JOIN ChatParticipants cp ON cp.ChatId = m.ChatId
LEFT JOIN IMessageStatus ms ON ms.MessageId = m.MessageId AND ms.UserId = cp.UserId
WHERE m.IsDeleted = 0
  AND m.SenderId <> cp.UserId
  AND (ms.Status IS NULL OR ms.Status <> 'Seen')
GROUP BY cp.UserId, m.ChatId;
GO

CREATE OR ALTER VIEW vw_MessageHistory AS
SELECT
    al.LogId,
    u.Username          AS ChangedBy,
    al.ChangeType,
    LEFT(al.OldText, 80) AS PreviousContent,
    al.ChangedAt
FROM MessageAuditLog al
JOIN IUsers u ON u.UserId = al.ChangedBy;
GO
