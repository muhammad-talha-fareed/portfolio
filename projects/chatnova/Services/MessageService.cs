using ChatNova.Data;
using ChatNova.Helpers;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ChatNova.Models;
namespace ChatNova.Services
{
    /// <summary>
    /// Send, Load, Edit, Delete messages
    /// All MessageText is AES encrypted before INSERT (text-type messages only)
    /// All MessageText is AES decrypted after SELECT (text-type messages only)
    /// </summary>
    public class MessageService
    {
        // -------------------------------------------------------
        // SEND MESSAGE (text — existing, unchanged)
        // -------------------------------------------------------
        public bool SendMessage(int chatId, int senderId, string plainText)
        {
            // 1. Check sender is not blocked by anyone in this chat
            if (IsBlockedInChat(chatId, senderId))
                throw new Exception("You are blocked and cannot send messages.");

            // 2. Encrypt before storing
            string encrypted = EncryptionHelper.Encrypt(plainText);

            string query = @"
                INSERT INTO IMessages (ChatId, SenderId, MessageText)
                VALUES (@ChatId, @SenderId, @MessageText);
                SELECT SCOPE_IDENTITY();";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ChatId",      chatId),
                new SqlParameter("@SenderId",    senderId),
                new SqlParameter("@MessageText", encrypted)
            };

            object result = DatabaseConnection.ExecuteScalar(query, parameters);
            int newMessageId = Convert.ToInt32(result);

            // 3. Insert Sent status for all participants except sender
            InsertMessageStatusForParticipants(chatId, newMessageId, senderId);

            return newMessageId > 0;
        }

        // -------------------------------------------------------
        // LOAD MESSAGES FOR CHAT
        // Updated: adds MessageType, ImagePath, VoicePath; guards decrypt by type
        // -------------------------------------------------------
        public List<IMessage> GetMessages(int chatId)
        {
            string query = @"
                SELECT m.MessageId, m.ChatId, m.SenderId,
                       m.MessageText, m.SentAt, m.EditedAt, m.IsDeleted,
                       m.ReplyToMessageId,
                       m.MessageType, m.ImagePath, m.VoicePath,
                       u.Username AS SenderName,
                       parent.MessageText AS ParentMessageText,
                       parent.MessageType AS ParentMessageType,
                       sender2.Username   AS ParentSenderName
                FROM IMessages m
                INNER JOIN IUsers u ON m.SenderId = u.UserId
                LEFT JOIN IMessages parent ON parent.MessageId = m.ReplyToMessageId
                LEFT JOIN IUsers sender2   ON parent.SenderId  = sender2.UserId
                WHERE m.ChatId = @ChatId
                ORDER BY m.SentAt ASC";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ChatId", chatId)
            };

            var messages = new List<IMessage>();

            var table = DatabaseConnection.ExecuteDataTable(query, parameters);

            foreach (System.Data.DataRow row in table.Rows)
            {
                bool isDeleted = (bool)row["IsDeleted"];

                // ✅ NEW: read MessageType before deciding how to handle MessageText
                string msgType = row["MessageType"] != DBNull.Value
                    ? row["MessageType"].ToString()
                    : "Text";

                // Decrypt only text messages; media rows store empty string
                string decryptedText;
                if (isDeleted)
                {
                    decryptedText = "🚫 This message was deleted";
                }
                else if (msgType == "Text")
                {
                    // ✅ Guard: only decrypt text messages
                    string raw = row["MessageText"]?.ToString() ?? string.Empty;
                    decryptedText = EncryptionHelper.Decrypt(raw);
                }
                else if (msgType == "Image")
                {
                    decryptedText = "📷 Image";
                }
                else if (msgType == "Voice")
                {
                    decryptedText = "🎤 Voice message";
                }
                else
                {
                    decryptedText = row["MessageText"]?.ToString() ?? "";
                }

                // Decrypt reply preview if present
                string replyPreviewText   = null;
                string replyPreviewSender = null;
                int? replyToMessageId     = null;

                if (row["ReplyToMessageId"] != DBNull.Value)
                {
                    replyToMessageId = Convert.ToInt32(row["ReplyToMessageId"]);

                    // ✅ NEW: parent may be Image or Voice — don't try to decrypt those
                    string parentType = row["ParentMessageType"] != DBNull.Value
                        ? row["ParentMessageType"].ToString()
                        : "Text";

                    if (row["ParentMessageText"] != DBNull.Value)
                    {
                        if (parentType == "Image")
                            replyPreviewText = "[Image]";
                        else if (parentType == "Voice")
                            replyPreviewText = "[Voice Message]";
                        else
                        {
                            string encParent = row["ParentMessageText"].ToString();
                            replyPreviewText = EncryptionHelper.Decrypt(encParent);
                        }
                    }
                    else
                    {
                        replyPreviewText = "[Message deleted]";
                    }

                    if (row["ParentSenderName"] != DBNull.Value)
                        replyPreviewSender = row["ParentSenderName"].ToString();
                }

                // ✅ NEW: read media paths
                string imagePath = row["ImagePath"] != DBNull.Value ? row["ImagePath"].ToString() : null;
                string voicePath = row["VoicePath"] != DBNull.Value ? row["VoicePath"].ToString() : null;

                messages.Add(new IMessage
                {
                    MessageId          = (int)row["MessageId"],
                    ChatId             = (int)row["ChatId"],
                    SenderId           = (int)row["SenderId"],
                    MessageText        = decryptedText,
                    SentAt             = (DateTime)row["SentAt"],
                    EditedAt           = row["EditedAt"] as DateTime?,
                    IsDeleted          = isDeleted,
                    SenderName         = row["SenderName"].ToString(),
                    IsMyMessage        = (int)row["SenderId"] == SessionManager.CurrentUserId,
                    ReplyToMessageId   = replyToMessageId,
                    ReplyPreviewText   = replyPreviewText,
                    ReplyPreviewSender = replyPreviewSender,
                    // ✅ NEW
                    MessageType = msgType,
                    ImagePath   = imagePath,
                    VoicePath   = voicePath
                });
            }

            if (messages.Count > 0)
            {
                var messageIds = string.Join(",", messages.Select(m => m.MessageId));
                string rxQuery = $@"
                    SELECT r.ReactionId, r.MessageId, r.UserId, r.ReactionType, r.CreatedAt, u.Username
                    FROM MessageReactions r
                    INNER JOIN IUsers u ON r.UserId = u.UserId
                    WHERE r.MessageId IN ({messageIds})";
                    
                var rxTable = DatabaseConnection.ExecuteDataTable(rxQuery);
                foreach (System.Data.DataRow rxRow in rxTable.Rows)
                {
                    int mId = (int)rxRow["MessageId"];
                    var msg = messages.FirstOrDefault(m => m.MessageId == mId);
                    if (msg != null)
                    {
                        msg.Reactions.Add(new MessageReaction
                        {
                            ReactionId   = (int)rxRow["ReactionId"],
                            MessageId    = mId,
                            UserId       = (int)rxRow["UserId"],
                            ReactionType = rxRow["ReactionType"].ToString(),
                            CreatedAt    = (DateTime)rxRow["CreatedAt"],
                            Username     = rxRow["Username"].ToString()
                        });
                    }
                }
            }

            return messages;
        }

        // -------------------------------------------------------
        // TOGGLE MESSAGE REACTION
        // -------------------------------------------------------
        public bool ToggleReaction(int messageId, int userId, string reactionType)
        {
            // 1. Check if reaction exists
            string checkQuery = "SELECT ReactionType FROM MessageReactions WHERE MessageId = @MessageId AND UserId = @UserId";
            SqlParameter[] pCheck = {
                new SqlParameter("@MessageId", messageId),
                new SqlParameter("@UserId", userId)
            };
            
            object existingTypeObj = DatabaseConnection.ExecuteScalar(checkQuery, pCheck);

            if (existingTypeObj != null)
            {
                string existingType = existingTypeObj.ToString();
                if (existingType == reactionType)
                {
                    // User clicked same reaction, remove it
                    string deleteQuery = "DELETE FROM MessageReactions WHERE MessageId = @MessageId AND UserId = @UserId";
                    SqlParameter[] pDelete = {
                        new SqlParameter("@MessageId", messageId),
                        new SqlParameter("@UserId", userId)
                    };
                    return DatabaseConnection.ExecuteNonQuery(deleteQuery, pDelete) > 0;
                }
                else
                {
                    // User clicked different reaction, update it
                    string updateQuery = "UPDATE MessageReactions SET ReactionType = @ReactionType WHERE MessageId = @MessageId AND UserId = @UserId";
                    SqlParameter[] pUpdate = {
                        new SqlParameter("@ReactionType", reactionType),
                        new SqlParameter("@MessageId", messageId),
                        new SqlParameter("@UserId", userId)
                    };
                    return DatabaseConnection.ExecuteNonQuery(updateQuery, pUpdate) > 0;
                }
            }
            else
            {
                // New reaction
                string insertQuery = "INSERT INTO MessageReactions (MessageId, UserId, ReactionType) VALUES (@MessageId, @UserId, @ReactionType)";
                SqlParameter[] pInsert = {
                    new SqlParameter("@ReactionType", reactionType),
                    new SqlParameter("@MessageId", messageId),
                    new SqlParameter("@UserId", userId)
                };
                return DatabaseConnection.ExecuteNonQuery(insertQuery, pInsert) > 0;
            }
        }

        // -------------------------------------------------------
        // EDIT MESSAGE
        // -------------------------------------------------------
        public bool EditMessage(int messageId, int senderId, string newPlainText)
        {
            string encrypted = EncryptionHelper.Encrypt(newPlainText);

            string query = @"
                UPDATE IMessages
                SET MessageText = @MessageText,
                    EditedAt    = GETDATE()
                WHERE MessageId = @MessageId
                  AND SenderId  = @SenderId
                  AND IsDeleted = 0";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MessageText", encrypted),
                new SqlParameter("@MessageId",   messageId),
                new SqlParameter("@SenderId",    senderId)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // -------------------------------------------------------
        // DELETE MESSAGE (soft delete)
        // -------------------------------------------------------
        public bool DeleteMessage(int messageId, int senderId)
        {
            string query = @"
                UPDATE IMessages
                SET IsDeleted = 1
                WHERE MessageId = @MessageId
                  AND SenderId  = @SenderId";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MessageId", messageId),
                new SqlParameter("@SenderId",  senderId)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // -------------------------------------------------------
        // UPDATE MESSAGE STATUS (Delivered / Seen)
        // -------------------------------------------------------
        public bool UpdateMessageStatus(int messageId, int userId, string status)
        {
            string query = @"
                UPDATE IMessageStatus
                SET Status    = @Status,
                    UpdatedAt = GETDATE()
                WHERE MessageId = @MessageId
                  AND UserId    = @UserId";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Status",    status),
                new SqlParameter("@MessageId", messageId),
                new SqlParameter("@UserId",    userId)
            };

            return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
        }

        // -------------------------------------------------------
        // PRIVATE: Insert Sent status for all chat participants
        // -------------------------------------------------------
        private void InsertMessageStatusForParticipants(
            int chatId, int messageId, int senderId)
        {
            string query = @"
                INSERT INTO IMessageStatus (MessageId, UserId, Status)
                SELECT @MessageId, UserId, 'Sent'
                FROM ChatParticipants
                WHERE ChatId = @ChatId
                  AND UserId != @SenderId";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MessageId", messageId),
                new SqlParameter("@ChatId",    chatId),
                new SqlParameter("@SenderId",  senderId)
            };

            DatabaseConnection.ExecuteNonQuery(query, parameters);
        }

        // -------------------------------------------------------
        // PRIVATE: Check if sender is blocked by anyone in chat
        // -------------------------------------------------------
        private bool IsBlockedInChat(int chatId, int senderId)
        {
            string query = @"
                SELECT COUNT(1)
                FROM BlockedContacts bc
                INNER JOIN ChatParticipants cp
                    ON bc.UserId = cp.UserId
                WHERE cp.ChatId        = @ChatId
                  AND bc.BlockedUserId = @SenderId";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ChatId",   chatId),
                new SqlParameter("@SenderId", senderId)
            };

            object result = DatabaseConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        // --- NEW: Feature 3 – Message Search ---

        /// <summary>
        /// Searches messages in the given chat that contain the keyword.
        /// Decrypts each result before returning. Uses LIKE with @parameter.
        /// </summary>
        public List<IMessage> SearchMessages(int chatId, string keyword)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword)) return new List<IMessage>();

                // We must load all messages then filter client-side after decrypt
                // because the stored text is AES-encrypted (LIKE on ciphertext is useless).
                var allMessages = GetMessages(chatId);

                string lowerKeyword = keyword.ToLowerInvariant();

                return allMessages
                    .Where(m => !m.IsDeleted
                             && m.MessageType == "Text"   // ✅ only search text messages
                             && m.MessageText != null
                             && m.MessageText.ToLowerInvariant().Contains(lowerKeyword))
                    .ToList();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.SearchMessages] " + ex.Message);
                return new List<IMessage>();
            }
        }

        // --- NEW: Feature 4 – Pinned Messages ---

        /// <summary>
        /// Pins a message in the given chat. Enforces the UNIQUE constraint (no duplicates).
        /// Returns true if pinned successfully.
        /// </summary>
        public bool PinMessage(int chatId, int messageId, int pinnedBy)
        {
            try
            {
                string query = @"
                    IF NOT EXISTS (
                        SELECT 1 FROM IPinnedMessages
                        WHERE ChatId = @ChatId AND MessageId = @MessageId
                    )
                    INSERT INTO IPinnedMessages (ChatId, MessageId, PinnedBy)
                    VALUES (@ChatId, @MessageId, @PinnedBy)";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ChatId",    chatId),
                    new SqlParameter("@MessageId", messageId),
                    new SqlParameter("@PinnedBy",  pinnedBy)
                };

                DatabaseConnection.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.PinMessage] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Unpins a message by its PinnedId primary key.
        /// </summary>
        public bool UnpinMessage(int pinnedId)
        {
            try
            {
                string query = "DELETE FROM IPinnedMessages WHERE PinnedId = @PinnedId";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@PinnedId", pinnedId)
                };
                return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.UnpinMessage] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Returns all pinned messages for the given chat, including decrypted preview text.
        /// Updated: aware of Image and Voice message types.
        /// </summary>
        public List<PinnedMessage> GetPinnedMessages(int chatId)
        {
            try
            {
                string query = @"
                    SELECT p.PinnedId, p.ChatId, p.MessageId, p.PinnedBy, p.PinnedAt,
                           m.MessageText, m.IsDeleted, m.MessageType,
                           u.Username AS PinnedByUsername
                    FROM IPinnedMessages p
                    INNER JOIN IMessages m ON p.MessageId = m.MessageId
                    INNER JOIN IUsers u   ON p.PinnedBy  = u.UserId
                    WHERE p.ChatId = @ChatId
                    ORDER BY p.PinnedAt DESC";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ChatId", chatId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                var result = new List<PinnedMessage>();

                foreach (System.Data.DataRow row in table.Rows)
                {
                    bool isDeleted = (bool)row["IsDeleted"];

                    // ✅ NEW: respect MessageType for pin preview
                    string msgType = row["MessageType"] != DBNull.Value
                        ? row["MessageType"].ToString()
                        : "Text";

                    string preview;
                    if (isDeleted)
                    {
                        preview = "[Message deleted]";
                    }
                    else if (msgType == "Image")
                    {
                        preview = "📷 [Image]";
                    }
                    else if (msgType == "Voice")
                    {
                        preview = "🎤 [Voice Message]";
                    }
                    else
                    {
                        string encText = row["MessageText"]?.ToString();
                        preview = string.IsNullOrEmpty(encText)
                            ? ""
                            : EncryptionHelper.Decrypt(encText);
                    }

                    // Truncate preview
                    if (preview != null && preview.Length > 60)
                        preview = preview.Substring(0, 60) + "…";

                    result.Add(new PinnedMessage
                    {
                        PinnedId         = (int)row["PinnedId"],
                        ChatId           = (int)row["ChatId"],
                        MessageId        = (int)row["MessageId"],
                        PinnedBy         = (int)row["PinnedBy"],
                        PinnedAt         = (DateTime)row["PinnedAt"],
                        MessagePreview   = preview,
                        PinnedByUsername = row["PinnedByUsername"]?.ToString()
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.GetPinnedMessages] " + ex.Message);
                return new List<PinnedMessage>();
            }
        }

        // --- NEW: Feature 7 – Message Reply ---

        /// <summary>
        /// Sends a message, optionally quoting a reply-to message.
        /// Encrypts content via EncryptionHelper before storing.
        /// </summary>
        public bool SendMessageWithReply(int chatId, int senderId, string plainText, int? replyToId)
        {
            try
            {
                // Block check
                if (IsBlockedInChat(chatId, senderId))
                    throw new Exception("You are blocked and cannot send messages.");

                string encrypted = EncryptionHelper.Encrypt(plainText);

                string query = @"
                    INSERT INTO IMessages (ChatId, SenderId, MessageText, ReplyToMessageId)
                    VALUES (@ChatId, @SenderId, @MessageText, @ReplyToMessageId);
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ChatId",          chatId),
                    new SqlParameter("@SenderId",         senderId),
                    new SqlParameter("@MessageText",      encrypted),
                    new SqlParameter("@ReplyToMessageId", (object)replyToId ?? DBNull.Value)
                };

                object result = DatabaseConnection.ExecuteScalar(query, parameters);
                int newMessageId = Convert.ToInt32(result);

                if (newMessageId > 0)
                    InsertMessageStatusForParticipants(chatId, newMessageId, senderId);

                return newMessageId > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.SendMessageWithReply] " + ex.Message);
                throw;
            }
        }

        /// <summary>
        /// Returns a single message with its reply preview fields populated.
        /// Both message and parent content are decrypted.
        /// If the parent message was deleted or not found, ReplyPreviewText = "[Message deleted]".
        /// Updated: handles Image and Voice parent messages.
        /// </summary>
        public IMessage GetMessageWithReplyPreview(int messageId)
        {
            try
            {
                string query = @"
                    SELECT m.MessageId, m.ChatId, m.SenderId,
                           m.MessageText, m.SentAt, m.EditedAt, m.IsDeleted,
                           m.ReplyToMessageId, m.MessageType, m.ImagePath, m.VoicePath,
                           u.Username AS SenderName,
                           parent.MessageText AS ParentMessageText,
                           parent.IsDeleted   AS ParentIsDeleted,
                           parent.MessageType AS ParentMessageType,
                           sender2.Username   AS ParentSenderName
                    FROM IMessages m
                    INNER JOIN IUsers u ON m.SenderId = u.UserId
                    LEFT JOIN IMessages parent ON parent.MessageId = m.ReplyToMessageId
                    LEFT JOIN IUsers sender2   ON parent.SenderId  = sender2.UserId
                    WHERE m.MessageId = @MessageId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MessageId", messageId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                if (table.Rows.Count == 0) return null;

                var row = table.Rows[0];
                bool isDeleted = (bool)row["IsDeleted"];
                string msgType = row["MessageType"] != DBNull.Value
                    ? row["MessageType"].ToString() : "Text";

                string decryptedText;
                if (isDeleted)
                    decryptedText = "🚫 This message was deleted";
                else if (msgType == "Text")
                    decryptedText = EncryptionHelper.Decrypt(row["MessageText"]?.ToString() ?? "");
                else if (msgType == "Image")
                    decryptedText = "📷 Image";
                else
                    decryptedText = "🎤 Voice message";

                string replyPreviewText   = null;
                string replyPreviewSender = null;
                int? replyToMessageId     = null;

                if (row["ReplyToMessageId"] != DBNull.Value)
                {
                    replyToMessageId = Convert.ToInt32(row["ReplyToMessageId"]);

                    bool parentExists    = row["ParentMessageText"] != DBNull.Value;
                    bool parentIsDeleted = parentExists && (bool)row["ParentIsDeleted"];
                    string parentType    = row["ParentMessageType"] != DBNull.Value
                        ? row["ParentMessageType"].ToString() : "Text";

                    if (!parentExists || parentIsDeleted)
                    {
                        replyPreviewText = "[Message deleted]";
                    }
                    else if (parentType == "Image")
                    {
                        replyPreviewText = "[Image]";
                    }
                    else if (parentType == "Voice")
                    {
                        replyPreviewText = "[Voice Message]";
                    }
                    else
                    {
                        replyPreviewText = EncryptionHelper.Decrypt(row["ParentMessageText"].ToString());
                    }

                    if (row["ParentSenderName"] != DBNull.Value)
                        replyPreviewSender = row["ParentSenderName"].ToString();
                }

                return new IMessage
                {
                    MessageId          = (int)row["MessageId"],
                    ChatId             = (int)row["ChatId"],
                    SenderId           = (int)row["SenderId"],
                    MessageText        = decryptedText,
                    SentAt             = (DateTime)row["SentAt"],
                    EditedAt           = row["EditedAt"] as DateTime?,
                    IsDeleted          = isDeleted,
                    SenderName         = row["SenderName"].ToString(),
                    IsMyMessage        = (int)row["SenderId"] == SessionManager.CurrentUserId,
                    ReplyToMessageId   = replyToMessageId,
                    ReplyPreviewText   = replyPreviewText,
                    ReplyPreviewSender = replyPreviewSender,
                    MessageType        = msgType,
                    ImagePath          = row["ImagePath"] != DBNull.Value ? row["ImagePath"].ToString() : null,
                    VoicePath          = row["VoicePath"] != DBNull.Value ? row["VoicePath"].ToString() : null
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.GetMessageWithReplyPreview] " + ex.Message);
                return null;
            }
        }

        // ✅ NEW: Feature 9 — Send Image Message
        /// <summary>
        /// Inserts an image message row. MessageText is stored as empty string (not NULL).
        /// The relative path is stored in ImagePath (e.g. "ChatMedia/Images/abc.jpg").
        /// </summary>
        public bool SendImageMessage(int chatId, int senderId, string relativeImagePath, int? replyToId = null)
        {
            try
            {
                if (IsBlockedInChat(chatId, senderId))
                    throw new Exception("You are blocked and cannot send messages.");

                string query = @"
                    INSERT INTO IMessages
                        (ChatId, SenderId, MessageText, MessageType, ImagePath, ReplyToMessageId)
                    VALUES
                        (@ChatId, @SenderId, '', 'Image', @ImagePath, @ReplyToMessageId);
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ChatId",          chatId),
                    new SqlParameter("@SenderId",         senderId),
                    new SqlParameter("@ImagePath",        relativeImagePath),
                    new SqlParameter("@ReplyToMessageId", (object)replyToId ?? DBNull.Value)
                };

                object result = DatabaseConnection.ExecuteScalar(query, parameters);
                int newMessageId = Convert.ToInt32(result);

                if (newMessageId > 0)
                    InsertMessageStatusForParticipants(chatId, newMessageId, senderId);

                return newMessageId > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.SendImageMessage] " + ex.Message);
                throw;
            }
        }

        // ✅ NEW: Feature 10 — Send Voice Message
        /// <summary>
        /// Inserts a voice message row. MessageText is stored as empty string (not NULL).
        /// The relative path is stored in VoicePath (e.g. "ChatMedia/Voice/abc.wav").
        /// </summary>
        public bool SendVoiceMessage(int chatId, int senderId, string relativeVoicePath, int? replyToId = null)
        {
            try
            {
                if (IsBlockedInChat(chatId, senderId))
                    throw new Exception("You are blocked and cannot send messages.");

                string query = @"
                    INSERT INTO IMessages
                        (ChatId, SenderId, MessageText, MessageType, VoicePath, ReplyToMessageId)
                    VALUES
                        (@ChatId, @SenderId, '', 'Voice', @VoicePath, @ReplyToMessageId);
                    SELECT SCOPE_IDENTITY();";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ChatId",          chatId),
                    new SqlParameter("@SenderId",         senderId),
                    new SqlParameter("@VoicePath",        relativeVoicePath),
                    new SqlParameter("@ReplyToMessageId", (object)replyToId ?? DBNull.Value)
                };

                object result = DatabaseConnection.ExecuteScalar(query, parameters);
                int newMessageId = Convert.ToInt32(result);

                if (newMessageId > 0)
                    InsertMessageStatusForParticipants(chatId, newMessageId, senderId);

                return newMessageId > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.SendVoiceMessage] " + ex.Message);
                throw;
            }
        }

        // ✅ NEW: Reply preview aware of media types
        /// <summary>
        /// Returns a short human-readable preview of a single message for use as a reply quote.
        /// - Text:  decrypted, truncated to 60 chars
        /// - Image: "[Image]"
        /// - Voice: "[Voice Message]"
        /// - Deleted / missing: "[Message deleted]"
        /// </summary>
        public string GetReplyPreview(int messageId)
        {
            try
            {
                string query = @"
                    SELECT MessageType, MessageText, IsDeleted
                    FROM IMessages
                    WHERE MessageId = @MessageId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MessageId", messageId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                if (table.Rows.Count == 0) return "[Message deleted]";

                var row       = table.Rows[0];
                bool deleted  = (bool)row["IsDeleted"];
                string mType  = row["MessageType"] != DBNull.Value
                    ? row["MessageType"].ToString() : "Text";

                if (deleted)    return "[Message deleted]";
                if (mType == "Image") return "[Image]";
                if (mType == "Voice") return "[Voice Message]";

                string enc = row["MessageText"]?.ToString() ?? "";
                string dec = EncryptionHelper.Decrypt(enc);
                return dec.Length > 60 ? dec.Substring(0, 60) + "…" : dec;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[MessageService.GetReplyPreview] " + ex.Message);
                return "[Message deleted]";
            }
        }
    }
}