using System;

namespace ChatNova.Models
{
    /// <summary>
    /// Maps to IPinnedMessages table in newChatNovaDB.
    /// Feature 4 — Pinned Messages.
    /// </summary>
    public class PinnedMessage
    {
        public int PinnedId { get; set; }           // PRIMARY KEY
        public int ChatId { get; set; }             // FK → Chats(ChatId)
        public int MessageId { get; set; }          // FK → IMessages(MessageId)
        public int PinnedBy { get; set; }           // FK → IUsers(UserId)
        public DateTime PinnedAt { get; set; }      // DEFAULT GETDATE()

        // UI / JOIN fields (not stored in DB)
        public string MessagePreview { get; set; }  // decrypted text snippet
        public string PinnedByUsername { get; set; } // loaded via JOIN

        public string GetFormattedPinnedAt()
        {
            return PinnedAt.Date == DateTime.Today
                ? PinnedAt.ToString("hh:mm tt")
                : PinnedAt.ToString("MMM dd, hh:mm tt");
        }
    }
}
