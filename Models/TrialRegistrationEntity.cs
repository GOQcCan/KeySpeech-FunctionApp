using Azure;
using Azure.Data.Tables;

namespace KeySpeech.FunctionApp.Models
{
    /// <summary>
    /// PartitionKey = ProductId, RowKey = SHA-256(HWID normalisé).
    /// Une ligne par machine et par produit : c'est l'unicité de la clé qui porte l'idempotence.
    /// Le webhook PayPal met à jour la même ligne à l'achat (LicenseType = Full, nouvelle licence).
    /// </summary>
    public sealed class TrialRegistrationEntity : ITableEntity
    {
        public string PartitionKey { get; set; } = default!;
        public string RowKey { get; set; } = default!;
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
        public string HardwareId { get; set; } = default!;
        public string? Email { get; set; }
        public string? AppVersion { get; set; }
        public string LicenseType { get; set; } = nameof(Models.LicenseType.Trial);
        public DateTimeOffset IssuedUtc { get; set; }
        public DateTimeOffset ExpiresUtc { get; set; }
        public string LicenseBase64 { get; set; } = default!;
        public string? ClientIp { get; set; }
        public DateTimeOffset? ConvertedUtc { get; set; }
    }
}
