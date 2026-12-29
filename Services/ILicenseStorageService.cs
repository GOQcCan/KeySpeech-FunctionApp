using KeySpeech.FunctionApp.Models;

namespace Keyspeech.FunctionApp.Services
{
    public interface ILicenseStorageService
    {
        Task<TrialRegistrationEntity> AddEntityAsync(string hardwareId, LicenseType type, string email, string appVersion, string clientIp);
        Task<TrialRegistrationEntity?> GetEntityIfExistsAsync(string hardwareId);
        Task<TrialRegistrationEntity> GetEntityAsync(string hardwareId);
        Task UpdateEntityAsync(TrialRegistrationEntity entity);
        string GetEntityRowKey(string hardwareId);
        DateTimeOffset LicenseExpiresUtc { get; }
    }
}