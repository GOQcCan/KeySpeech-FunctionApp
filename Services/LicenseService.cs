using Keyspeech.FunctionApp.Configuration;
using KeySpeech.FunctionApp.Configuration;
using KeySpeech.FunctionApp.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Keyspeech.FunctionApp.Services;

public partial class LicenseService(
    LicenseConfiguration config,
    IOptions<TrialOptions> options,
    ILogger<LicenseService> logger) : ILicenseService
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Génération de licence pour {HardwareID}")]
    private partial void LogGeneratingLicense(string hardwareID);

    public byte[] GenerateLicense(string hardwareID)
    {
        LogGeneratingLicense(hardwareID);

        LicenseGenerator licensegen = new();
        licensegen.LoadMasterKeyFromString(config.MasterKey);
        licensegen.HardwareID_Board = config.HardwareIdBoard;
        licensegen.HardwareID_HDD = config.HardwareIdHdd;
        licensegen.HardwareID_MAC = config.HardwareIdMac;
        licensegen.HardwareID_CPU = config.HardwareIdCpu;
        licensegen.Hardware_Enabled = config.HardwareEnabled;
        licensegen.HardwareID = hardwareID;
        licensegen.Individual_Licensing_Behaviour = config.IndividualLicensingBehaviour;
        licensegen.AddAdditonalLicenseInformation("LicenseType", config.LicenseType);

        return licensegen.CreateLicenseFile();
    }

    public byte[] GenerateTrialLicense(string hardwareID)
    {
        LogGeneratingLicense(hardwareID);

        LicenseGenerator licensegen = new();
        licensegen.LoadMasterKeyFromString(config.MasterKey);
        licensegen.HardwareID_Board = config.HardwareIdBoard;
        licensegen.HardwareID_HDD = config.HardwareIdHdd;
        licensegen.HardwareID_MAC = config.HardwareIdMac;
        licensegen.HardwareID_CPU = config.HardwareIdCpu;
        licensegen.Hardware_Enabled = config.HardwareEnabled;
        licensegen.HardwareID = hardwareID;
        licensegen.Evaluation_Enabled = true;
        licensegen.Evaluation_Type = EvaluationType.Trial_Days;
        licensegen.Evaluation_Time = options.Value.TrialDays;
        licensegen.Individual_Licensing_Behaviour = config.IndividualLicensingBehaviour;
        licensegen.AddAdditonalLicenseInformation("LicenseType", nameof(LicenseType.Trial));

        return licensegen.CreateLicenseFile();
    }
}