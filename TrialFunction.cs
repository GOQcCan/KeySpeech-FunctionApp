using Azure;
using Keyspeech.FunctionApp.Services;
using KeySpeech.FunctionApp.Extensions;
using KeySpeech.FunctionApp.Models;
using KeySpeech.FunctionApp.Validation;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace KeySpeech.FunctionApp;

public partial class TrialFunction(
    ILicenseStorageService licenseStorageService,
    ILogger<TrialFunction> logger)
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Essai existant renvoyé pour {RowKey} (type {LicenseType})")]
    private partial void LogExistingLicense(string rowKey, string licenseType);
    [LoggerMessage(Level = LogLevel.Information, Message = "Course détectée pour {RowKey}, licence du gagnant renvoyée")]
    private partial void LogConcurrentLicense(string rowKey);
    [LoggerMessage(Level = LogLevel.Information, Message = "Nouvel essai émis pour {RowKey}, expire {Expires:o}")]
    private partial void LogNewLicense(string rowKey, DateTimeOffset expires);

    [Function("Trial")]
    public async Task<HttpResponseData> Trial(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "trial")] 
        HttpRequestData req)
    {
        TrialRequest? body;
        try
        {
            body = await req.ReadFromJsonAsync<TrialRequest>();
        }
        catch (JsonException)
        {
            return await req.BadRequestResponseAsync("Corps JSON invalide.");
        }

        var validationError = TrialRequestValidator.Validate(body);
        if (validationError is not null)
            return await req.BadRequestResponseAsync(validationError);

        var existing = await licenseStorageService.GetEntityIfExistsAsync(body!.HardwareId);

        if (existing is not null)
        {
            LogExistingLicense(existing.RowKey, existing.LicenseType);
            return await req.OkResponseAsync(BuildOkResponse(existing));
        }

        TrialRegistrationEntity entity;
        try
        {
            entity = await licenseStorageService.AddEntityAsync(
                        body!.HardwareId,
                        LicenseType.Trial,
                        body.Email?.Trim() ?? "",
                        body.AppVersion ?? "",
                        req.FunctionContext.GetHttpContext()?.Connection?.RemoteIpAddress?.ToString() ?? "");
        }
        catch (RequestFailedException ex) when (ex.Status == StatusCodes.Status409Conflict)
        {
            entity = await licenseStorageService.GetEntityAsync(body!.HardwareId);
            LogConcurrentLicense(entity.RowKey);
            return await req.OkResponseAsync(BuildOkResponse(entity));
        }

        LogNewLicense(entity.RowKey, entity.ExpiresUtc);
        return await req.CreatedResponseAsync(BuildCreatedResponse(entity));
    }

    private static TrialResponse BuildOkResponse(TrialRegistrationEntity e) =>
        new(e.LicenseBase64,
            e.LicenseType,
            e.LicenseType == nameof(LicenseType.Trial) ? e.ExpiresUtc : null,
            false);

    private static TrialResponse BuildCreatedResponse(TrialRegistrationEntity e) =>
        new(e.LicenseBase64,
            e.LicenseType,
            e.LicenseType == nameof(LicenseType.Trial) ? e.ExpiresUtc : null,
            true);
}