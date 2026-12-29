using KeySpeech.FunctionApp.Models;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace KeySpeech.FunctionApp.Validation
{
    public static partial class TrialRequestValidator
    {
        // À ajuster au format exact des HWID produits par ta configuration Reactor.
        [GeneratedRegex(@"^[A-Za-z0-9\-]{8,256}$")]
        private static partial Regex HwidPattern();

        public static string? Validate(TrialRequest? r)
        {
            if (r is null) return "Corps de requête manquant.";
            if (string.IsNullOrWhiteSpace(r.HardwareId) || !HwidPattern().IsMatch(r.HardwareId.Trim()))
                return "HardwareId invalide.";
            if (!string.IsNullOrWhiteSpace(r.Email) &&
                (r.Email.Length > 254 || !MailAddress.TryCreate(r.Email.Trim(), out _)))
                return "Email invalide.";
            if (r.AppVersion is { Length: > 32 })
                return "AppVersion trop long.";
            return null;
        }
    }
}
