-- ================================================================
-- DATABASE TRIGGERS AND AUTOMATION
-- Contains automated tasks, triggers and stored procedures.
-- Run this AFTER the Complete_Database_Setup.sql has been executed.
-- ================================================================

USE newChatNovaDB;
GO

-- ==============================================================================
-- 1. CREATE OR ALTER PROCEDURE sp_CleanupExpiredNotes (Feature 5)
-- ==============================================================================
CREATE OR ALTER PROCEDURE sp_CleanupExpiredNotes AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM IUserNotes
    WHERE ExpiresAt < GETDATE();

    PRINT CAST(@@ROWCOUNT AS VARCHAR) + ' expired note(s) deleted.';
END;
GO

-- ==============================================================================
-- 2. Trigger trg_AutoNotifyOnMessage (Feature 1)
-- ==============================================================================
-- FIRES ON: AFTER INSERT on IMessages
-- DOES: Automatically inserts a Notification for every participant in the chat 
--       (except the sender) when a new message is sent.
-- WHY: Ensures users are seamlessly alerted of new messages at the database level.
CREATE OR ALTER TRIGGER trg_AutoNotifyOnMessage
ON IMessages
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO Notifications (UserId, Title, Message, IsRead, CreatedAt)
    SELECT 
        cp.UserId,
        'New Message',
        'You have a new message in your chat.',
        0,
        GETDATE()
    FROM INSERTED i
    JOIN ChatParticipants cp ON cp.ChatId = i.ChatId
    WHERE cp.UserId <> i.SenderId;
END;
GO

-- ==============================================================================
-- 3. Trigger trg_UpdateLastSeen (Feature 2)
-- ==============================================================================
-- FIRES ON: AFTER UPDATE on IUsers
-- DOES: Sets LastSeen to the current time when a user logs out (IsActive 1 -> 0).
-- WHY: Tracks when users log off automatically.
CREATE OR ALTER TRIGGER trg_UpdateLastSeen
ON IUsers
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    IF UPDATE(IsActive)
    BEGIN
        UPDATE u
        SET LastSeen = GETDATE()
        FROM IUsers u
        JOIN INSERTED i ON u.UserId = i.UserId
        JOIN DELETED d ON u.UserId = d.UserId
        WHERE i.IsActive = 0 AND d.IsActive = 1;
    END
END;
GO

-- ==============================================================================
-- 4. Trigger trg_UpdateChatLastMessage (Feature 4)
-- ==============================================================================
-- FIRES ON: AFTER INSERT on IMessages
-- DOES: Updates LastMessagePreview, LastMessageAt, and LastMessageType in the Chats table.
-- WHY: Avoids expensive JOINs and aggregations when displaying the main chat list.
CREATE OR ALTER TRIGGER trg_UpdateChatLastMessage
ON IMessages
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE c
    SET 
        LastMessagePreview = CASE
            WHEN i.MessageType = 'Text'  THEN LEFT(i.MessageText, 40)
            WHEN i.MessageType = 'Image' THEN '[Image]'
            WHEN i.MessageType = 'Voice' THEN '[Voice Message]'
            ELSE '[Message]'
        END,
        LastMessageAt   = i.SentAt,
        LastMessageType = i.MessageType
    FROM Chats c
    JOIN INSERTED i ON c.ChatId = i.ChatId;
END;
GO

-- ==============================================================================
-- 5. Trigger trg_MessageAuditLog (Feature 6)
-- ==============================================================================
-- FIRES ON: AFTER UPDATE on IMessages
-- DOES: Logs Edits and Deletions into MessageAuditLog.
-- WHY: Maintains an immutable audit trail of modified or deleted messages.
CREATE OR ALTER TRIGGER trg_MessageAuditLog
ON IMessages
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Detect Edits
    INSERT INTO MessageAuditLog (MessageId, ChangedBy, ChangeType, OldText, ChangedAt)
    SELECT 
        i.MessageId, 
        i.SenderId, 
        'Edit', 
        d.MessageText, 
        GETDATE()
    FROM INSERTED i
    JOIN DELETED d ON i.MessageId = d.MessageId
    WHERE i.EditedAt IS NOT NULL AND d.EditedAt IS NULL;

    -- Detect Deletions
    INSERT INTO MessageAuditLog (MessageId, ChangedBy, ChangeType, OldText, ChangedAt)
    SELECT 
        i.MessageId, 
        i.SenderId, 
        'Delete', 
        d.MessageText, 
        GETDATE()
    FROM INSERTED i
    JOIN DELETED d ON i.MessageId = d.MessageId
    WHERE i.IsDeleted = 1 AND d.IsDeleted = 0;
END;
GO
