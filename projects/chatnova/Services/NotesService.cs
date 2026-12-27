using ChatNova.Data;
using ChatNova.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace ChatNova.Services
{
    /// <summary>
    /// Feature 6 — Instagram-Style Notes (24h expiry).
    /// Create, retrieve, and clean up user notes.
    /// </summary>
    public class NotesService
    {
        // --- NEW: Feature 6 – Notes Service ---

        /// <summary>
        /// Creates a note for the user (max 60 chars).
        /// Deletes any existing note for this user first (one note per user).
        /// Returns true if the note was saved successfully.
        /// </summary>
        public bool CreateNote(int userId, string noteText)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(noteText)) return false;
                if (noteText.Length > 60) noteText = noteText.Substring(0, 60);

                // Delete existing note first (one-note-per-user rule)
                string deleteQuery = "DELETE FROM IUserNotes WHERE UserId = @UserId";
                SqlParameter[] deleteParams =
                {
                    new SqlParameter("@UserId", userId)
                };
                DatabaseConnection.ExecuteNonQuery(deleteQuery, deleteParams);

                // Insert new note
                string insertQuery = @"
                    INSERT INTO IUserNotes (UserId, NoteText)
                    VALUES (@UserId, @NoteText)";

                SqlParameter[] insertParams =
                {
                    new SqlParameter("@UserId",   userId),
                    new SqlParameter("@NoteText", noteText)
                };

                return DatabaseConnection.ExecuteNonQuery(insertQuery, insertParams) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.CreateNote] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Returns the active (non-expired) note for the given user.
        /// Returns null if no active note exists.
        /// </summary>
        public UserNote GetActiveNote(int userId)
        {
            try
            {
                string query = @"
                    SELECT NoteId, UserId, NoteText, CreatedAt, ExpiresAt
                    FROM IUserNotes
                    WHERE UserId = @UserId
                      AND ExpiresAt > GETDATE()";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserId", userId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                if (table.Rows.Count == 0) return null;

                var row = table.Rows[0];
                return new UserNote
                {
                    NoteId    = (int)row["NoteId"],
                    UserId    = (int)row["UserId"],
                    NoteText  = row["NoteText"].ToString(),
                    CreatedAt = (DateTime)row["CreatedAt"],
                    ExpiresAt = (DateTime)row["ExpiresAt"]
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.GetActiveNote] " + ex.Message);
                return null;
            }
        }

        /// <summary>
        /// Returns active notes for a list of contact user IDs (for display in contact list).
        /// Returns an empty list if contactIds is null/empty or on error.
        /// </summary>
        public List<UserNote> GetContactsNotes(List<int> contactIds)
        {
            try
            {
                if (contactIds == null || contactIds.Count == 0)
                    return new List<UserNote>();

                // Build parameterized IN clause
                var paramNames = new List<string>();
                var parameters = new List<SqlParameter>();
                for (int i = 0; i < contactIds.Count; i++)
                {
                    string paramName = "@ContactId" + i;
                    paramNames.Add(paramName);
                    parameters.Add(new SqlParameter(paramName, contactIds[i]));
                }

                string inClause = string.Join(",", paramNames);
                string query = $@"
                    SELECT n.NoteId, n.UserId, n.NoteText, n.CreatedAt, n.ExpiresAt,
                           u.Username
                    FROM IUserNotes n
                    INNER JOIN IUsers u ON n.UserId = u.UserId
                    WHERE n.UserId IN ({inClause})
                      AND n.ExpiresAt > GETDATE()";

                var table = DatabaseConnection.ExecuteDataTable(query, parameters.ToArray());
                var result = new List<UserNote>();

                foreach (System.Data.DataRow row in table.Rows)
                {
                    result.Add(new UserNote
                    {
                        NoteId    = (int)row["NoteId"],
                        UserId    = (int)row["UserId"],
                        NoteText  = row["NoteText"].ToString(),
                        CreatedAt = (DateTime)row["CreatedAt"],
                        ExpiresAt = (DateTime)row["ExpiresAt"],
                        Username  = row["Username"].ToString()
                    });
                }

                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.GetContactsNotes] " + ex.Message);
                return new List<UserNote>();
            }
        }

        /// <summary>
        /// Deletes all expired notes from the IUserNotes table.
        /// Called on ChatForm_Load to keep the table clean.
        /// </summary>
        public void DeleteExpiredNotes()
        {
            try
            {
                DatabaseConnection.ExecuteNonQuery("EXEC sp_CleanupExpiredNotes");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.DeleteExpiredNotes] " + ex.Message);
                // Silent — cleanup failure must never crash the app
            }
        }

        /// <summary>
        /// Deletes the active note for a user. Returns true if deleted.
        /// </summary>
        public bool DeleteNote(int userId)
        {
            try
            {
                string query = "DELETE FROM IUserNotes WHERE UserId = @UserId";
                SqlParameter[] parameters = { new SqlParameter("@UserId", userId) };
                return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.DeleteNote] " + ex.Message);
                return false;
            }
        }


        // ──────────────────────────────────────────────────────
        // FEATURE 8 — Note Likes
        // ──────────────────────────────────────────────────────

        /// <summary>
        /// Toggles a like on a note. Returns true if the note is now liked, false if unliked.
        /// </summary>
        public bool ToggleLike(int noteId, int likerUserId)
        {
            try
            {
                // Check if already liked
                string checkQuery = @"
                    SELECT COUNT(1) FROM IUserNoteLikes
                    WHERE NoteId = @NoteId AND LikedBy = @LikedBy";
                SqlParameter[] checkParams =
                {
                    new SqlParameter("@NoteId",  noteId),
                    new SqlParameter("@LikedBy", likerUserId)
                };
                var checkTable = DatabaseConnection.ExecuteDataTable(checkQuery, checkParams);
                bool alreadyLiked = Convert.ToInt32(checkTable.Rows[0][0]) > 0;

                if (alreadyLiked)
                {
                    string deleteQuery = @"
                        DELETE FROM IUserNoteLikes
                        WHERE NoteId = @NoteId AND LikedBy = @LikedBy";
                    SqlParameter[] deleteParams =
                    {
                        new SqlParameter("@NoteId",  noteId),
                        new SqlParameter("@LikedBy", likerUserId)
                    };
                    DatabaseConnection.ExecuteNonQuery(deleteQuery, deleteParams);
                    return false; // now unliked
                }
                else
                {
                    string insertQuery = @"
                        INSERT INTO IUserNoteLikes (NoteId, LikedBy)
                        VALUES (@NoteId, @LikedBy)";
                    SqlParameter[] insertParams =
                    {
                        new SqlParameter("@NoteId",  noteId),
                        new SqlParameter("@LikedBy", likerUserId)
                    };
                    DatabaseConnection.ExecuteNonQuery(insertQuery, insertParams);
                    return true; // now liked
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.ToggleLike] " + ex.Message);
                throw; // throw to UI so it can display error if migration is missing
            }
        }

        /// <summary>
        /// Returns the list of usernames who have liked a given note.
        /// </summary>
        public List<string> GetNoteLikers(int noteId)
        {
            try
            {
                string query = @"
                    SELECT u.Username
                    FROM IUserNoteLikes nl
                    INNER JOIN IUsers u ON nl.LikedBy = u.UserId
                    WHERE nl.NoteId = @NoteId
                    ORDER BY nl.LikedAt ASC";
                SqlParameter[] parameters = { new SqlParameter("@NoteId", noteId) };
                var table = DatabaseConnection.ExecuteDataTable(query, parameters);

                var result = new List<string>();
                foreach (System.Data.DataRow row in table.Rows)
                    result.Add(row["Username"].ToString());
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.GetNoteLikers] " + ex.Message);
                return new List<string>();
            }
        }

        /// <summary>
        /// Returns the active note for a user, enriched with like count, likers and whether
        /// the requesting user has liked it.
        /// </summary>
        public UserNote GetActiveNoteWithLikes(int noteOwnerUserId, int requestingUserId)
        {
            try
            {
                string query = @"
                    SELECT n.NoteId, n.UserId, n.NoteText, n.CreatedAt, n.ExpiresAt,
                           u.Username,
                           (SELECT COUNT(1) FROM IUserNoteLikes WHERE NoteId = n.NoteId) AS LikeCount,
                           (SELECT COUNT(1) FROM IUserNoteLikes WHERE NoteId = n.NoteId AND LikedBy = @RequestingUserId) AS IsLikedByMe
                    FROM IUserNotes n
                    INNER JOIN IUsers u ON n.UserId = u.UserId
                    WHERE n.UserId = @OwnerId
                      AND n.ExpiresAt > GETDATE()";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@OwnerId",          noteOwnerUserId),
                    new SqlParameter("@RequestingUserId", requestingUserId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                if (table.Rows.Count == 0) return null;

                var row = table.Rows[0];
                int noteId = (int)row["NoteId"];

                var note = new UserNote
                {
                    NoteId      = noteId,
                    UserId      = (int)row["UserId"],
                    NoteText    = row["NoteText"].ToString(),
                    CreatedAt   = (DateTime)row["CreatedAt"],
                    ExpiresAt   = (DateTime)row["ExpiresAt"],
                    Username    = row["Username"].ToString(),
                    LikeCount   = Convert.ToInt32(row["LikeCount"]),
                    IsLikedByMe = Convert.ToInt32(row["IsLikedByMe"]) > 0,
                    Likers      = new List<string>()
                };

                // If the requesting user IS the owner, load the full likers list
                if (noteOwnerUserId == requestingUserId)
                    note.Likers = GetNoteLikers(noteId);

                return note;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[NotesService.GetActiveNoteWithLikes] " + ex.Message);
                return null;
            }
        }
    }
}
