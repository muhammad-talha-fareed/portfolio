using System;

namespace ChatNova.Models
{
    /// <summary>
    /// Maps to IUserNotes table in newChatNovaDB.
    /// Feature 6 — Instagram-Style Notes (24h expiry).
    /// </summary>
    public class UserNote
    {
        public int NoteId { get; set; }             // PRIMARY KEY
        public int UserId { get; set; }             // FK → IUsers(UserId)
        public string NoteText { get; set; }        // max 60 chars
        public DateTime CreatedAt { get; set; }     // DEFAULT GETDATE()
        public DateTime ExpiresAt { get; set; }     // PERSISTED computed: CreatedAt + 24h

        // UI helper fields (not stored in DB)
        public string Username { get; set; }        // loaded via JOIN
        public int    LikeCount { get; set; }       // total likes on this note
        public bool   IsLikedByMe { get; set; }     // has the current user liked this?
        public System.Collections.Generic.List<string> Likers { get; set; } = new System.Collections.Generic.List<string>(); // names of likers (owner-only view)

        /// <summary>Returns human-readable time remaining until expiry.</summary>
        public string GetTimeRemaining()
        {
            try
            {
                TimeSpan remaining = ExpiresAt - DateTime.Now;
                if (remaining <= TimeSpan.Zero) return "expired";
                if (remaining.TotalHours >= 1)
                    return $"expires in {(int)remaining.TotalHours}h";
                return $"expires in {(int)remaining.TotalMinutes}m";
            }
            catch
            {
                return "";
            }
        }

        public bool IsExpired() => DateTime.Now >= ExpiresAt;
    }
}
