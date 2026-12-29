namespace KeySpeech.FunctionApp.Models
{
    /// <param name="License">Fichier .license encodé en base64.</param>
    /// <param name="Type">"Trial" ou "Full" (si le HWID a déjà acheté).</param>
    /// <param name="ExpiresUtc">Null pour une licence complète.</param>
    /// <param name="IsNew">true = premier essai pour ce HWID (201), false = licence existante renvoyée (200).</param>
    public sealed record TrialResponse(string License, string Type, DateTimeOffset? ExpiresUtc, bool IsNew);
}
