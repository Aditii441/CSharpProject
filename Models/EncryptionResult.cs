namespace SecureCommunicationSimulator.Models
{
    public class EncryptionResult
    {
        public string OriginalMessage { get; set; } = "";
        public string EncryptedMessage { get; set; } = "";
        public string DecryptedMessage { get; set; } = "";
        public string EncryptionMethod { get; set; } = "";
    }
}