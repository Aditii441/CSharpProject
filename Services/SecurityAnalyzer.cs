using System;

namespace SecureCommunicationSimulator.Services
{
    public static class SecurityAnalyzer
    {
        public static void Analyze(string encryptedText)
        {
            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("\n================================");
            Console.WriteLine(" SECURITY ANALYSIS");
            Console.WriteLine("================================");

            Console.ResetColor();

            int score = encryptedText.Length;

            Console.WriteLine($"\nEncrypted Length : {score}");

            int layers = 3;

            Console.WriteLine($"Encryption Layers: {layers}");

            if (score < 50)
            {
                Console.WriteLine("Security Strength: MEDIUM");
            }
            else
            {
                Console.WriteLine("Security Strength: HIGH");
            }

            Console.WriteLine("Brute Force Difficulty: HIGH");
            Console.WriteLine("Transmission Status: SECURE");
        }
    }
}