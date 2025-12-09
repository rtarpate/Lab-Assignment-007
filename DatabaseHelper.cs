using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Assignment_007
{
    public static class DatabaseHelper
    {
        // FINAL connection string using SQL Authentication
        private static readonly string connectionString =
              @"Server=ASHTONPC002\SQLEXPRESS,14330;Database=LabAssignment007;User ID=sa;Password=MySaPassword123;";



        // Hash password (SHA256)
        public static string HashPassword(string password)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(bytes);
            }
        }

        // Create new user in SQL database
        public static async Task<bool> CreateUserAsync(string username, string password)
        {
            string hash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();

                // Check for duplicate username
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @u";

                using (SqlCommand cmd = new SqlCommand(checkQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    int count = (int)await cmd.ExecuteScalarAsync();

                    if (count > 0)
                        return false; // Username already exists
                }

                // Insert new user
                string insertQuery =
                    "INSERT INTO Users (Username, PasswordHash) VALUES (@u, @p)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", hash);

                    await cmd.ExecuteNonQueryAsync();
                }
            }

            return true;
        }

        // Validate login
        public static async Task<bool> ValidateLoginAsync(string username, string password)
        {
            string hash = HashPassword(password);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                await conn.OpenAsync();

                string query =
                    "SELECT COUNT(*) FROM Users WHERE Username = @u AND PasswordHash = @p";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@u", username);
                    cmd.Parameters.AddWithValue("@p", hash);

                    int count = (int)await cmd.ExecuteScalarAsync();
                    return count > 0;
                }
            }
        }

        // Optional test function
        public static void TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                }

                System.Diagnostics.Debug.WriteLine("SQL (sa) connection successful!");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("SQL error: " + ex.Message);
            }
        }
    }
}
