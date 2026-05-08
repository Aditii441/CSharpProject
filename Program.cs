using System;
using System.Threading;
using SecureCommunicationSimulator.Utilities;
using SecureCommunicationSimulator.Services;

namespace SecureCommunicationSimulator
{
    class Program
    {
        static void Main(string[] args)
        {
            DisplayHelper.ShowTitle();

            DisplayHelper.ShowMenu();

            Console.Write("\nEnter your choice: ");
            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RunCaesarCipher();
                    break;

                case "2":
                    RunBinaryEncoding();
                    break;

                case "3":
                    RunXorEncryption();
                    break;

                case "4":
                    RunMultiLayerEncryption();
                    break;

                case "5":
                    Console.WriteLine("\nExiting application...");
                    break;

                default:
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid Choice!");
                    Console.ResetColor();
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        static void RunCaesarCipher()
        {
            DisplayHelper.ShowSection("CAESAR CIPHER ENCRYPTION");

            string message = InputHelper.ReadMessage();

            int shift = InputHelper.ReadShiftValue();

            string encrypted =
                CaesarCipherService.Encrypt(message, shift);

            string decrypted =
                CaesarCipherService.Decrypt(encrypted, shift);

            DisplayHelper.ShowSummary(message, encrypted, decrypted);
        }

        static void RunBinaryEncoding()
        {
            DisplayHelper.ShowSection("BINARY ENCODING");

            string message = InputHelper.ReadMessage();

            string binary =
                BinaryService.ConvertToBinary(message);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\nFINAL BINARY OUTPUT:");
            Console.WriteLine(binary);

            Console.ResetColor();
        }

        static void RunXorEncryption()
        {
            DisplayHelper.ShowSection("XOR ENCRYPTION");

            string message = InputHelper.ReadMessage();

            Console.Write("\nEnter XOR Key: ");
            string key = Console.ReadLine() ?? "key";

            string encrypted =
                XorEncryptionService.Encrypt(message, key);

            string decrypted =
                XorEncryptionService.Decrypt(encrypted, key);

            DisplayHelper.ShowSummary(message, encrypted, decrypted);
        }

        static void RunMultiLayerEncryption()
        {
            DisplayHelper.ShowSection("MULTI-LAYER ENCRYPTION");

            string message = InputHelper.ReadMessage();

            int shift = InputHelper.ReadShiftValue();

            Console.Write("\nEnter XOR Key: ");
            string key = Console.ReadLine() ?? "key";

            Console.ForegroundColor = ConsoleColor.Magenta;

            Console.WriteLine("\nInitializing Secure Transmission Pipeline...");
            Thread.Sleep(1000);

            Console.WriteLine("Applying Encryption Layers...");
            Thread.Sleep(1000);

            Console.ResetColor();

            string finalEncrypted =
                MultiLayerEncryptionService.Encrypt(
                    message,
                    shift,
                    key);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n========================================");
            Console.WriteLine(" FINAL ENCRYPTED OUTPUT");
            Console.WriteLine("========================================");

            Console.WriteLine(finalEncrypted);

            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nSimulating Secure Transmission...");
            Thread.Sleep(1500);

            Console.WriteLine("Transmission Completed Successfully.");

            Console.ResetColor();

            string decrypted =
                MultiLayerEncryptionService.Decrypt(
                    finalEncrypted,
                    shift,
                    key);

            Console.ForegroundColor = ConsoleColor.Green;

            Console.WriteLine("\n========================================");
            Console.WriteLine(" FINAL DECRYPTED MESSAGE");
            Console.WriteLine("========================================");

            Console.WriteLine(decrypted);

            Console.ResetColor();

            SecurityAnalyzer.Analyze(finalEncrypted);
        }
    }
}