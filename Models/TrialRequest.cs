namespace KeySpeech.FunctionApp.Models
{
    public sealed record TrialRequest(string HardwareId, string? Email, string? AppVersion);
}
