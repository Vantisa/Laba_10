using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace WpfApp1
{
    public static class PasswordHasher
    {
        private const int Iterations = 3;
        private const int MemorySizeKb = 65536;
        private const int Parallelism = 1;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Пароль не может быть пустым!");

            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            Argon2id argon2 = null;
            try
            {
                argon2 = new Argon2id(Encoding.UTF8.GetBytes(password));
                argon2.Salt = salt;
                argon2.DegreeOfParallelism = Parallelism;
                argon2.Iterations = Iterations;
                argon2.MemorySize = MemorySizeKb;

                byte[] hash = argon2.GetBytes(HashSize);

                byte[] combined = new byte[salt.Length + hash.Length];
                Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                Buffer.BlockCopy(hash, 0, combined, salt.Length, hash.Length);

                return Convert.ToBase64String(combined);
            }
            finally
            {
                if (argon2 != null)
                    argon2.Dispose();
            }
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrEmpty(storedHash))
                return false;

            try
            {
                byte[] combined = Convert.FromBase64String(storedHash);

                if (combined.Length < SaltSize + HashSize)
                    return false;

                byte[] salt = combined.Take(SaltSize).ToArray();
                byte[] originalHash = combined.Skip(SaltSize).Take(HashSize).ToArray();

                Argon2id argon2 = null;
                try
                {
                    argon2 = new Argon2id(Encoding.UTF8.GetBytes(password));
                    argon2.Salt = salt;
                    argon2.DegreeOfParallelism = Parallelism;
                    argon2.Iterations = Iterations;
                    argon2.MemorySize = MemorySizeKb;

                    byte[] newHash = argon2.GetBytes(HashSize);

                    return FixedTimeEquals(originalHash, newHash);
                }
                finally
                {
                    if (argon2 != null)
                        argon2.Dispose();
                }
            }
            catch
            {
                return false;
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;

            int diff = 0;
            for (int i = 0; i < a.Length; i++)
            {
                diff |= a[i] ^ b[i];
            }
            return diff == 0;
        }
    }
}