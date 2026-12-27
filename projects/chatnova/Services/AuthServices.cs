using ChatNova.Data;
using ChatNova.Helpers;
using ChatNova.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChatNova.Services
{
    /// <summary>
    /// Handles Register + Login
    /// Uses BCrypt for password — stores hash only
    /// </summary>
    public class AuthService
    {
        // -------------------------------------------------------
        // REGISTER
        // -------------------------------------------------------
        public bool Register(string username, string plainPassword,
                     string email, string phoneNumber)
        {
            // Convert empty strings to null explicitly
            if (string.IsNullOrWhiteSpace(email)) email = null;
            if (string.IsNullOrWhiteSpace(phoneNumber)) phoneNumber = null;

            // Hash password
            string hashedPassword = PasswordHelper.HashPassword(plainPassword);

            string query = @"
        INSERT INTO IUsers 
            (Username, PasswordHash, Email, PhoneNumber)
        VALUES 
            (@Username, @PasswordHash, @Email, @PhoneNumber)";

            SqlParameter[] parameters =
            {
        new SqlParameter("@Username",     username),
        new SqlParameter("@PasswordHash", hashedPassword),
        new SqlParameter("@Email",        (object)email       ?? DBNull.Value),
        new SqlParameter("@PhoneNumber",  (object)phoneNumber ?? DBNull.Value)
    };

            try
            {
                int rows = DatabaseConnection.ExecuteNonQuery(query, parameters);
                return rows > 0;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    throw new Exception("Username, email or phone already exists.");
                throw;
            }
        }

        // -------------------------------------------------------
        // LOGIN
        // -------------------------------------------------------
        public IUser Login(string usernameOrEmail, string plainPassword)
        {
            string query = @"
                SELECT UserId, Username, PasswordHash,
                       Email, PhoneNumber, IsActive
                FROM IUsers
                WHERE (Username = @Input OR Email = @Input)
                  AND IsActive = 1";

            SqlParameter[] parameters =
            {
                new SqlParameter("@Input", usernameOrEmail)
            };

            using (var reader = DatabaseConnection.ExecuteReader(query, parameters))
            {
                if (!reader.Read())
                    throw new Exception("User not found.");

                string storedHash = reader["PasswordHash"].ToString();

                // Verify BCrypt hash
                if (!PasswordHelper.VerifyPassword(plainPassword, storedHash))
                    throw new Exception("Incorrect password.");

                // Build user object
                IUser user = new IUser
                {
                    UserId = (int)reader["UserId"],
                    Username = reader["Username"].ToString(),
                    PasswordHash = storedHash,
                    Email = reader["Email"] as string,
                    PhoneNumber = reader["PhoneNumber"] as string,
                    IsActive = (bool)reader["IsActive"]
                };

                // Save to session
                SessionManager.Login(user);
                return user;
            }
        }

        // -------------------------------------------------------
        // LOGOUT
        // -------------------------------------------------------
        public void Logout()
        {
            SessionManager.Logout();
        }

        // -------------------------------------------------------
        // CHECK IF USERNAME EXISTS
        // -------------------------------------------------------
        public bool UsernameExists(string username)
        {
            string query = "SELECT COUNT(1) FROM IUsers WHERE Username = @Username";
            SqlParameter[] parameters =
            {
                new SqlParameter("@Username", username)
            };
            object result = DatabaseConnection.ExecuteScalar(query, parameters);
            return Convert.ToInt32(result) > 0;
        }

        // --- NEW: Feature 1 – Profile Picture ---

        /// <summary>
        /// Stores profile picture bytes for the given user.
        /// Returns true if the update succeeded.
        /// </summary>
        public bool UpdateProfilePicture(int userId, byte[] imageBytes)
        {
            try
            {
                if (imageBytes == null || imageBytes.Length == 0) return false;

                string query = @"
                    UPDATE IUsers
                    SET ProfilePicture = @ProfilePicture
                    WHERE UserId = @UserId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ProfilePicture", imageBytes),
                    new SqlParameter("@UserId", userId)
                };

                return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.UpdateProfilePicture] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Retrieves profile picture bytes for the given user.
        /// Returns null if no picture is set.
        /// </summary>
        public byte[] GetProfilePicture(int userId)
        {
            try
            {
                string query = "SELECT ProfilePicture FROM IUsers WHERE UserId = @UserId";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserId", userId)
                };

                object result = DatabaseConnection.ExecuteScalar(query, parameters);
                if (result == null || result == DBNull.Value) return null;
                return result as byte[];
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.GetProfilePicture] " + ex.Message);
                return null;
            }
        }

        // --- NEW: Feature 2 – User Bio ---

        /// <summary>
        /// Updates the bio for the given user. Enforces 150-char limit server-side.
        /// Returns true if update succeeded.
        /// </summary>
        public bool UpdateBio(int userId, string bio)
        {
            try
            {
                if (bio == null) bio = string.Empty;
                if (bio.Length > 150)
                    bio = bio.Substring(0, 150);

                string query = @"
                    UPDATE IUsers
                    SET Bio = @Bio
                    WHERE UserId = @UserId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@Bio", (object)bio ?? DBNull.Value),
                    new SqlParameter("@UserId", userId)
                };

                return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.UpdateBio] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Returns a fully populated IUser object including new fields.
        /// </summary>
        public IUser GetUserProfile(int userId)
        {
            try
            {
                string query = @"
                    SELECT UserId, Username, Email, PhoneNumber,
                           IsActive, CreatedAt, Bio, ThemePreference,
                           ProfilePicture, ProfilePicturePath
                    FROM IUsers
                    WHERE UserId = @UserId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserId", userId)
                };

                var table = DatabaseConnection.ExecuteDataTable(query, parameters);
                if (table.Rows.Count == 0) return null;

                var row = table.Rows[0];
                return new IUser
                {
                    UserId             = (int)row["UserId"],
                    Username           = row["Username"].ToString(),
                    Email              = row["Email"] as string,
                    PhoneNumber        = row["PhoneNumber"] as string,
                    IsActive           = (bool)row["IsActive"],
                    CreatedAt          = (DateTime)row["CreatedAt"],
                    Bio                = row["Bio"] as string,
                    ThemePreference    = row["ThemePreference"] != DBNull.Value
                                            ? row["ThemePreference"].ToString()
                                            : "Dark",
                    ProfilePicture     = row["ProfilePicture"] as byte[],
                    ProfilePicturePath = row["ProfilePicturePath"] as string
                };
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.GetUserProfile] " + ex.Message);
                return null;
            }
        }

        // --- NEW: Feature 5 – Theme Preference ---

        /// <summary>
        /// Saves the user's chosen theme ("Dark" or "Light").
        /// </summary>
        public bool UpdateThemePreference(int userId, string theme)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(theme)) theme = "Dark";
                if (theme != "Dark" && theme != "Light") theme = "Dark";

                string query = @"
                    UPDATE IUsers
                    SET ThemePreference = @ThemePreference
                    WHERE UserId = @UserId";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@ThemePreference", theme),
                    new SqlParameter("@UserId", userId)
                };

                return DatabaseConnection.ExecuteNonQuery(query, parameters) > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.UpdateThemePreference] " + ex.Message);
                return false;
            }
        }

        /// <summary>
        /// Returns "Dark" or "Light". Falls back to "Dark" on any error.
        /// </summary>
        public string GetThemePreference(int userId)
        {
            try
            {
                string query = "SELECT ThemePreference FROM IUsers WHERE UserId = @UserId";
                SqlParameter[] parameters =
                {
                    new SqlParameter("@UserId", userId)
                };

                object result = DatabaseConnection.ExecuteScalar(query, parameters);
                if (result == null || result == DBNull.Value) return "Dark";
                string theme = result.ToString();
                return (theme == "Light") ? "Light" : "Dark";
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("[AuthService.GetThemePreference] " + ex.Message);
                return "Dark";
            }
        }
    }
}
