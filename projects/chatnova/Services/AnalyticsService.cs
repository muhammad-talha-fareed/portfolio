using ChatNova.Data;
using ChatNova.Forms;
using ChatNova.Models;
using System;
using System.Data.SqlClient;

namespace ChatNova.Services
{
    /// <summary>
    /// Provides read-only KPI metrics for the Analytics Dashboard.
    /// All queries are parameterized SELECT statements — no writes, no string concatenation.
    /// Follows the same static-DatabaseConnection pattern used by all existing ChatNova services.
    /// </summary>
    public class AnalyticsService
    {
        // ─── No injected dependency — matches existing service pattern ───────
        // All services in this project call DatabaseConnection static methods directly.

        // =========================================================
        // GetTotalUsers
        // =========================================================

        /// <summary>
        /// Returns the total number of registered users.
        /// Queries: Users
        /// </summary>
        public int GetTotalUsers()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM IUsers";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalUsers] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetActiveUsers
        // =========================================================

        /// <summary>
        /// Returns the count of users where IsActive = 1.
        /// Queries: Users
        /// </summary>
        public int GetActiveUsers()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM IUsers WHERE IsActive = 1";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetActiveUsers] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetTotalChats
        // =========================================================

        /// <summary>
        /// Returns the total number of chat rooms (private + group).
        /// Queries: Chats
        /// </summary>
        public int GetTotalChats()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM Chats";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalChats] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetTotalMessages
        // =========================================================

        /// <summary>
        /// Returns the total number of non-deleted messages.
        /// Queries: Messages
        /// </summary>
        public int GetTotalMessages()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM IMessages WHERE IsDeleted = 0";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalMessages] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetMessagesToday
        // =========================================================

        /// <summary>
        /// Returns the count of non-deleted messages sent today (date comparison, no time component).
        /// Queries: Messages
        /// </summary>
        public int GetMessagesToday()
        {
            try
            {
                const string sql = @"
                    SELECT COUNT(*)
                    FROM   IMessages
                    WHERE  IsDeleted = 0
                      AND  CAST(SentAt AS DATE) = CAST(GETDATE() AS DATE)";

                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetMessagesToday] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetTotalGroups
        // =========================================================

        /// <summary>
        /// Returns the total number of group chats.
        /// Queries: Groups
        /// </summary>
        public int GetTotalGroups()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM Groups";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalGroups] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetTotalNotes
        // =========================================================

        /// <summary>
        /// Returns the count of active (non-expired) notes.
        /// Queries: UserNotes
        /// </summary>
        public int GetTotalNotes()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM IUserNotes WHERE ExpiresAt > GETDATE()";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalNotes] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetTotalContacts
        // =========================================================

        /// <summary>
        /// Returns the total number of contact relationships.
        /// Queries: Contacts
        /// </summary>
        public int GetTotalContacts()
        {
            try
            {
                const string sql = "SELECT COUNT(*) FROM Contacts";
                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetTotalContacts] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetMostActiveUser
        // =========================================================

        /// <summary>
        /// Returns the username and message count of the user who has sent the most
        /// non-deleted messages. Returns ("No data", 0) when the Messages table is empty.
        /// Queries: Messages, Users
        /// </summary>
        public (string username, int count) GetMostActiveUser()
        {
            try
            {
                const string sql = @"
                    SELECT TOP 1
                           u.Username,
                           COUNT(*) AS MsgCount
                    FROM   IMessages m
                    JOIN   IUsers    u ON u.UserId = m.SenderId
                    WHERE  m.IsDeleted = 0
                    GROUP BY m.SenderId, u.Username
                    ORDER BY COUNT(*) DESC";

                using (var reader = DatabaseConnection.ExecuteReader(sql))
                {
                    if (reader.Read())
                    {
                        string username = reader["Username"].ToString();
                        int    count    = Convert.ToInt32(reader["MsgCount"]);
                        return (username, count);
                    }
                }

                return ("No data", 0);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetMostActiveUser] " + ex.Message);
                return ("Unknown", 0);
            }
        }

        // =========================================================
        // GetMessagesThisWeek
        // =========================================================

        /// <summary>
        /// Returns the count of non-deleted messages sent in the last 7 days.
        /// Queries: Messages
        /// </summary>
        public int GetMessagesThisWeek()
        {
            try
            {
                const string sql = @"
                    SELECT COUNT(*)
                    FROM   IMessages
                    WHERE  IsDeleted = 0
                      AND  SentAt >= DATEADD(DAY, -7, GETDATE())";

                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetMessagesThisWeek] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetMessagesThisMonth
        // =========================================================

        /// <summary>
        /// Returns the count of non-deleted messages sent in the last 30 days.
        /// Queries: Messages
        /// </summary>
        public int GetMessagesThisMonth()
        {
            try
            {
                const string sql = @"
                    SELECT COUNT(*)
                    FROM   IMessages
                    WHERE  IsDeleted = 0
                      AND  SentAt >= DATEADD(DAY, -30, GETDATE())";

                object result = DatabaseConnection.ExecuteScalar(sql);
                return result == null || result == DBNull.Value ? 0 : Convert.ToInt32(result);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetMessagesThisMonth] " + ex.Message);
                return 0;
            }
        }

        // =========================================================
        // GetAllStats  — aggregate call used by the Dashboard
        // =========================================================

        /// <summary>
        /// Aggregates all KPI metrics into a single <see cref="AnalyticsData"/> object.
        /// Shows a <see cref="DarkMessageBox"/> error and returns <c>null</c> on failure.
        /// </summary>
        public AnalyticsData GetAllStats()
        {
            try
            {
                var (username, msgCount) = GetMostActiveUser();

                return new AnalyticsData
                {
                    TotalUsers           = GetTotalUsers(),
                    ActiveUsers          = GetActiveUsers(),
                    TotalChats           = GetTotalChats(),
                    TotalMessages        = GetTotalMessages(),
                    MessagesToday        = GetMessagesToday(),
                    TotalGroups          = GetTotalGroups(),
                    TotalNotes           = GetTotalNotes(),
                    TotalContacts        = GetTotalContacts(),
                    MostActiveUsername   = username,
                    MostActiveUserCount  = msgCount,
                    MessagesThisWeek     = GetMessagesThisWeek(),
                    MessagesThisMonth    = GetMessagesThisMonth()
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AnalyticsService.GetAllStats] " + ex.Message);
                DarkMessageBox.ShowError(null, "Could not load analytics data: " + ex.Message, "Analytics Error");
                return null;
            }
        }
    }
}
