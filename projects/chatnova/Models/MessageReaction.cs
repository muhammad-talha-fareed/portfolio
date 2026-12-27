using System;

namespace ChatNova.Models
{
    public class MessageReaction
    {
        public int ReactionId { get; set; }
        public int MessageId { get; set; }
        public int UserId { get; set; }
        public string ReactionType { get; set; }
        public DateTime CreatedAt { get; set; }

        // UI Helpers
        public string Username { get; set; } // Loaded via JOIN
    }
}
