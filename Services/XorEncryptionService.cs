using System;
using System.Text;

namespace SecureCommunicationSimulator.Services
{
    public static class XorEncryptionService
    {
        public static string Encrypt(string text, string key)
        {
            StringBuilder result = new StringBuilder();

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nXOR Encryption Process:");
            Console.WriteLine("--------------------------------");

            Console.ResetColor();

            for (int i = 0; i < text.Length; i++)
            {
                char encryptedChar =
                    (char)(text[i] ^ key[i % key.Length]);

                string hexValue =
                    ((int)encryptedChar).ToString("X2");

                Console.WriteLine(
                    $"{text[i]} XOR {key[i % key.Length]} → {hexValue}");

                result.Append(hexValue + " ");
            }

            return result.ToString();
        }

        public static string Decrypt(string encryptedHex, string key)
        {
            StringBuilder result = new StringBuilder();

            string[] hexValues =
                encryptedHex.Split(
                    ' ',
                    StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < hexValues.Length; i++)
            {
                int value =
                    Convert.ToInt32(hexValues[i], 16);

                char decryptedChar =
                    (char)(value ^ key[i % key.Length]);

                result.Append(decryptedChar);
            }

            return result.ToString();
        }
    }
}