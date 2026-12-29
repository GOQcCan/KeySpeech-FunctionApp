namespace KeySpeech.FunctionApp.Configuration
{
    public sealed class TrialOptions
    {
        public const string Section = "Trial";
        public string ProductId { get; set; } = "keyspeech";
        public int TrialDays { get; set; } = 30;
        public string TableName { get; set; } = "TrialRegistrations";
    }
}
