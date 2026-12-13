using System;
using System.Security.Cryptography;
using System.Text;
namespace HotelManager.Core.Services
{
    // Format compatible avec les comptes fictifs du script SQL.
    public static class PasswordService
    {
        private const int Iterations = 600000;
        public static string Hacher(string motDePasse)
        {
            byte[] sel = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(motDePasse),
                sel, Iterations, HashAlgorithmName.SHA256, 32);
            return $"PBKDF2-SHA256${Iterations}${Convert.ToBase64String(sel)}${Convert.ToBase64String(hash)}";
        }
        public static bool Verifier(string motDePasse, string passwordHash)
        {
            if (string.IsNullOrEmpty(passwordHash) || motDePasse == null) return false;
            string[] parties = passwordHash.Split('$');
            if (parties.Length != 4 || parties[0] != "PBKDF2-SHA256" ||
                !int.TryParse(parties[1], out int n) || n < 100000 || n > 2000000)
                return false;
            try
            {
                byte[] sel = Convert.FromBase64String(parties[2]);
                byte[] attendu = Convert.FromBase64String(parties[3]);
                if (sel.Length != 16 || attendu.Length != 32) return false;
                byte[] calcule = Rfc2898DeriveBytes.Pbkdf2(Encoding.UTF8.GetBytes(motDePasse),
                    sel, n, HashAlgorithmName.SHA256, 32);
                return CryptographicOperations.FixedTimeEquals(calcule, attendu);
            }
            catch (FormatException) { return false; }
        }
    }
}
