using System.Security.Cryptography;
using System.Text;

namespace databaseProject.Helpers
{
    public static class PasswordHasher
    {
        // Hashes a plain-text password using SHA-256 and returns it as a
        // lowercase hex string. Centralized here so every page uses the
        // exact same hashing logic instead of repeating it.
        public static string Hash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
