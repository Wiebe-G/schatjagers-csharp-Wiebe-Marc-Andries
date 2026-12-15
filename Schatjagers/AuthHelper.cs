// Authentication + SQL-escaping helper.
//   - sql(value): quote/escape user input for a string literal in a DBHelper
//     query (stops SQL injection when you build SQL by concatenation).
//     Prefer the parameterised DBHelper overloads where you can.
//   - HashPassword / VerifyPassword: PBKDF2 (SHA256, 100k iters) stored as
//     "salt.hash" so passwords are never plain text.
//   - Role constants + isStaff(), and loggedinroleid for the current session.
//
// USAGE
//   DataTable u = DBHelper.getdataTable(
//       "SELECT id, role_id, password FROM `user` WHERE email = @email",
//       new Dictionary<string, object> { { "@email", txtEmail.Text.Trim() } });
//   if (AuthHelper.VerifyPassword(txtPassword.Text, u.Rows[0]["password"].ToString())) { ... }
//   // on register:
//   string stored = AuthHelper.HashPassword(newPassword);

using System.Security.Cryptography;

namespace Schatjagers
{
    internal class AuthHelper
    {
        public static int loggedinroleid = 0; // matches role.id: 1 = admin, 2 = speler
        public static string loggedinusername = "";

        // Must match the rows in the `role` table.
        public const int RoleAdmin = 1;
        public const int RolePlayer = 2;

        // user.status
        public const int StatusBlocked = 0;
        public const int StatusActive = 1;

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100000;

        public static bool isStaff(int roleId)
        {
            return roleId == RoleAdmin;
        }

        public static void Logout()
        {
            DBHelper.loggedinuserid = 0;
            loggedinroleid = 0;
            loggedinusername = "";
        }

        // Puts user input in quotes for a DBHelper query, e.g.
        //   "WHERE Email = " + AuthHelper.sql(txtEmail.Text).
        // Quotes and backslashes are escaped, so input can't break out (SQL injection).
        public static string sql(string value)
        {
            return "'" + value.Trim().Replace("\\", "\\\\").Replace("'", "''") + "'";
        }

        // Turns a password into "salt.hash" so it is never stored as plain text.
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash(password, salt));
        }

        public static bool VerifyPassword(string password, string? storedHash)
        {
            if (string.IsNullOrEmpty(storedHash)) return false;
            string[] parts = storedHash.Split('.');
            if (parts.Length != 2) return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);
                byte[] expected = Convert.FromBase64String(parts[1]);
                return CryptographicOperations.FixedTimeEquals(hash(password, salt), expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static byte[] hash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        }
    }
}
