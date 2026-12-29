using System.Security.Cryptography;
using System.Text;

namespace KeySpeech.FunctionApp.Helpers
{
    public static class HardwareIdKey
    {
        public static string Normalize(string hwid) => hwid.Trim().ToUpperInvariant();

        /// <summary>
        /// RowKey interdit '/', '\', '#', '?' et les caractères de contrôle.
        /// Le hash donne une clé sûre, de longueur fixe, et évite d'exposer le HWID brut dans la clé.
        /// </summary>
        public static string ToRowKey(string normalizedHwid) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(normalizedHwid)));
    }
}
