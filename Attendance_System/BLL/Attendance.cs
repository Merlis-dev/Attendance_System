using System;
using System.Data;
using System.Data.SqlClient;

namespace Attendance_System.BLL
{
    // Minimal implementation to satisfy FormLogin usage.
    // Adjust logic to match your application's schema and security (hashing, salting, etc.).
    public static class Attendance
    {
        public static string IsValidNamePass(string name, string password, string connectionString)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
                return string.Empty;

            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "SELECT COUNT(1) FROM Users WHERE Username = @u AND Password = @p";
                    cmd.Parameters.AddWithValue("@u", name);
                    cmd.Parameters.AddWithValue("@p", password);

                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result != null && Convert.ToInt32(result) > 0)
                    {
                        return name; // return non-empty string to indicate success
                    }
                }
            }
            catch
            {
                // swallow exceptions for now - consider logging and better error handling
            }

            return string.Empty;
        }
    }
}
