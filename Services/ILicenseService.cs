namespace Keyspeech.FunctionApp.Services;

public interface ILicenseService
{
    byte[] GenerateLicense(string hardwareID);
    byte[] GenerateTrialLicense(string hardwareID);
}