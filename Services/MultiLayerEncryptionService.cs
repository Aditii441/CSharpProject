using System;

namespace SecureCommunicationSimulator.Services
{
    public static class MultiLayerEncryptionService
    {
        public static string Encrypt(
            string message,
            int shift,
            string key)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nSTEP 1: Caesar Cipher");
            Console.ResetColor();

            string caesar =
                CaesarCipherService.Encrypt(message, shift);

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nSTEP 2: Binary Encoding");
            Console.ResetColor();

            string binary =
                BinaryService.ConvertToBinary(caesar);

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nSTEP 3: XOR Encryption");
            Console.ResetColor();

            string xor =
                XorEncryptionService.Encrypt(binary, key);

            return xor;
        }

        public static string Decrypt(
            string encrypted,
            int shift,
            string key)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nDecrypting XOR Layer...");
            Console.ResetColor();

            string xorDecrypted =
                XorEncryptionService.Decrypt(encrypted, key);

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("Reversing Caesar Cipher...");
            Console.ResetColor();

            string cleanedBinary =
                xorDecrypted.Replace(" ", "");

            return CaesarCipherService.Decrypt(
                ExtractOriginalText(cleanedBinary),
                shift);
        }

        private static string ExtractOriginalText(string binary)
        {
            string result = "";

            for (int i = 0; i < binary.Length; i += 8)
            {
                if (i + 8 <= binary.Length)
                {
                    string chunk =
                        binary.Substring(i, 8);

                    int ascii =
                        Convert.ToInt32(chunk, 2);

                    result += (char)ascii;
                }
            }

            return result;
        }
    }
}