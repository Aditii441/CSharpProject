using System;

namespace SecureCommunicationSimulator.Utilities
{
    public static class DisplayHelper
    {
        public static void ShowTitle()
        {
            Console.Clear();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("=================================================");
            Console.WriteLine("      SECURE COMMUNICATION SIMULATOR");
            Console.WriteLine("=================================================");

            Console.ResetColor();

            Console.WriteLine("\nMulti-Layer Encryption & Secure Transmission");
        }

        public static void ShowMenu()
        {
            Console.WriteLine("\nChoose an Option:");
            Console.WriteLine("1. Caesar Cipher Encryption");
            Console.WriteLine("2. Binary Encoding");
            Console.WriteLine("3. XOR Encryption");
            Console.WriteLine("4. Multi-Layer Encryption");
            Console.WriteLine("5. Exit");
        }

        public static void ShowSection(string title)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\n-----------------------------------------");
            Console.WriteLine(title);
            Console.WriteLine("-----------------------------------------");

            Console.ResetColor();
        }

        public static void ShowSummary(
            string original,
            string encrypted,
            string decrypted)
        {
            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n================================");
            Console.WriteLine(" ENCRYPTION SUMMARY");
            Console.WriteLine("================================");

            Console.WriteLine($"\nOriginal Message : {original}");
            Console.WriteLine($"Encrypted Message: {encrypted}");
            Console.WriteLine($"Decrypted Message: {decrypted}");

            Console.ResetColor();
        }
    }
}