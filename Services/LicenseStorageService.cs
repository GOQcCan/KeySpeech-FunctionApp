using Azure.Data.Tables;
using KeySpeech.FunctionApp.Configuration;
using KeySpeech.FunctionApp.Helpers;
using KeySpeech.FunctionApp.Models;
using Microsoft.Extensions.Options;

namespace Keyspeech.FunctionApp.Services
{
    public class LicenseStorageService(
        TimeProvider clock,
        IOptions<TrialOptions> options,
        TableClient table,
        ILicenseService licenseService) : ILicenseStorageService
    {
        public DateTimeOffset LicenseExpiresUtc
        {
            get
            {
                var now = clock.GetUtcNow();
                return now.AddDays(options.Value.TrialDays);
            }
        }

        public string GetEntityRowKey(string hardwareId)
        {
            var hwid = HardwareIdKey.Normalize(hardwareId);
            return HardwareIdKey.ToRowKey(hwid);
        }

        public async Task<TrialRegistrationEntity?> GetEntityIfExistsAsync(string hardwareId)
        {
            var rowKey = GetEntityRowKey(hardwareId);
            var entity = await table.GetEntityIfExistsAsync<TrialRegistrationEntity>(options.Value.ProductId, rowKey);
            return entity.HasValue ? entity.Value : null;
        }

        public async Task<TrialRegistrationEntity> GetEntityAsync(string hardwareId)
        {
            var rowKey = GetEntityRowKey(hardwareId);
            return await table.GetEntityAsync<TrialRegistrationEntity>(options.Value.ProductId, rowKey);
        }

        public async Task<TrialRegistrationEntity> AddEntityAsync(string hardwareId, LicenseType type, string email, string appVersion, string clientIp)
        {
            var licenseBytes = licenseService.GenerateTrialLicense(HardwareIdKey.Normalize(hardwareId));
            var entity = new TrialRegistrationEntity
            {
                PartitionKey = options.Value.ProductId,
                RowKey = GetEntityRowKey(hardwareId),
                HardwareId = HardwareIdKey.Normalize(hardwareId),
                Email = email,
                AppVersion = appVersion,
                LicenseType = type.ToString(),
                IssuedUtc = clock.GetUtcNow(),
                ExpiresUtc = LicenseExpiresUtc,
                LicenseBase64 = Convert.ToBase64String(licenseBytes),
                ClientIp = clientIp
            };

            await table.AddEntityAsync(entity);
            return entity;
        }

        public async Task UpdateEntityAsync(TrialRegistrationEntity entity)
        {
            await table.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Replace);
        }
    }
}
