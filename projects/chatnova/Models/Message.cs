using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatNova.Models
{
    /// <summary>
    /// Maps exactly to IMessages table in newChatNovaDB
    /// </summary>
    public class IMessage
    {
        // ===========================================================
        // EXACT MATCH TO IMessages TABLE COLUMNS
        // ===========================================================

        public int MessageId { get; set; }

        public int ChatId { get; set; }            // was ConversationID — FIXED

        public int SenderId { get; set; }

        /// <summary>
        /// Stored ENCRYPTED in DB — never display raw
        /// Always decrypt before showing in UI
        /// Only populated for MessageType == "Text"
        /// </summary>
        public string MessageText { get; set; }    // was Content — FIXED

        public DateTime SentAt { get; set; }

        public DateTime? EditedAt { get; set; }    // was missing — ADDED

        public bool IsDeleted { get; set; }        // DEFAULT 0

        // --- NEW: Feature 7 – Message Reply ---
        public int? ReplyToMessageId { get; set; }      // NEW — stored in DB, nullable FK
        public string ReplyPreviewText { get; set; }    // NEW — not stored; fetched via JOIN
        public string ReplyPreviewSender { get; set; }  // NEW — not stored; fetched via JOIN

        // ✅ NEW: Feature 9/10 – Media Messages
        /// <summary>
        /// "Text" | "Image" | "Voice" — maps to IMessages.MessageType (DEFAULT 'Text')
        /// </summary>
        public string MessageType { get; set; } = "Text";  // ✅ NEW

        /// <summary>
        /// Relative path from Application.StartupPath — e.g. "ChatMedia/Images/abc123.jpg"
        /// Null for non-image messages.
        /// </summary>
        public string ImagePath { get; set; }              // ✅ NEW

        /// <summary>
        /// Relative path from Application.StartupPath — e.g. "ChatMedia/Voice/abc123.wav"
        /// Null for non-voice messages.
        /// </summary>
        public string VoicePath { get; set; }              // ✅ NEW

        /// <summary>Convenience: true when MessageType == "Image"</summary>
        public bool IsImageMessage => MessageType == "Image";  // ✅ NEW

        /// <summary>Convenience: true when MessageType == "Voice"</summary>
        public bool IsVoiceMessage => MessageType == "Voice";  // ✅ NEW

        // ===========================================================
        // UI / JOIN FIELDS (not stored in DB)
        // ===========================================================

        public string SenderName { get; set; }     // loaded via JOIN
        public bool IsMyMessage { get; set; }      // set in UI layer
        public List<MessageReaction> Reactions { get; set; } = new List<MessageReaction>();

        // ===========================================================
        // CONSTRUCTORS
        // ===========================================================

        public IMessage()
        {
            IsDeleted   = false;
            SentAt      = DateTime.Now;
            MessageType = "Text";
        }

        public IMessage(int chatId, int senderId, string encryptedMessageText)
        {
            ChatId      = chatId;
            SenderId    = senderId;
            MessageText = encryptedMessageText;
            IsDeleted   = false;
            SentAt      = DateTime.Now;
            MessageType = "Text";
        }

        // ===========================================================
        // UI HELPERS
        // ===========================================================

        public string GetFormattedTime()
        {
            return SentAt.Date == DateTime.Today
                ? SentAt.ToString("hh:mm tt")
                : SentAt.ToString("MMM dd, hh:mm tt");
        }

        public string GetPreview(string decryptedText)
        {
            if (IsDeleted) return "🚫 This message was deleted";
            // ✅ NEW: media previews
            if (IsImageMessage) return "📷 Image";
            if (IsVoiceMessage) return "🎤 Voice message";
            if (string.IsNullOrWhiteSpace(decryptedText)) return "";
            return decryptedText.Length > 40
                ? decryptedText.Substring(0, 40) + "..."
                : decryptedText;
        }

        public bool IsEdited() => EditedAt.HasValue;

        // ===========================================================
        // VALIDATION
        // ===========================================================

        public bool IsValid()
        {
            if (ChatId <= 0 || SenderId <= 0) return false;
            // Image and Voice messages have empty MessageText — that is valid
            if (MessageType == "Image") return !string.IsNullOrEmpty(ImagePath);
            if (MessageType == "Voice") return !string.IsNullOrEmpty(VoicePath);
            return !string.IsNullOrWhiteSpace(MessageText);
        }

        public override string ToString() =>
            $"[{SentAt:HH:mm}] Msg#{MessageId} ({MessageType}) by User#{SenderId} in Chat#{ChatId}";
    }
}