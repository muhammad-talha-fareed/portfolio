namespace ChatNova.Models
{
    /// <summary>
    /// Immutable data bag returned by <see cref="ChatNova.Services.AnalyticsService.GetAllStats"/>.
    /// Populated once per refresh cycle and passed to <c>AnalyticsForm</c> for display.
    /// </summary>
    public class AnalyticsData
    {
        /// <summary>Total registered users in the Users table.</summary>
        public int TotalUsers { get; set; }

        /// <summary>Users with IsActive = 1.</summary>
        public int ActiveUsers { get; set; }

        /// <summary>Total rows in the Chats table.</summary>
        public int TotalChats { get; set; }

        /// <summary>Total non-deleted messages.</summary>
        public int TotalMessages { get; set; }

        /// <summary>Non-deleted messages sent today (CAST(SentAt AS DATE) = today).</summary>
        public int MessagesToday { get; set; }

        /// <summary>Total rows in the Groups table.</summary>
        public int TotalGroups { get; set; }

        /// <summary>Active (non-expired) notes in UserNotes.</summary>
        public int TotalNotes { get; set; }

        /// <summary>Total rows in the Contacts table.</summary>
        public int TotalContacts { get; set; }

        /// <summary>Username of the user who has sent the most non-deleted messages.</summary>
        public string MostActiveUsername { get; set; }

        /// <summary>Message count for the most active user.</summary>
        public int MostActiveUserCount { get; set; }

        /// <summary>Non-deleted messages sent in the last 7 days.</summary>
        public int MessagesThisWeek { get; set; }

        /// <summary>Non-deleted messages sent in the last 30 days.</summary>
        public int MessagesThisMonth { get; set; }
    }
}
