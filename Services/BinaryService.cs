using System;
using System.Text;

namespace SecureCommunicationSimulator.Services
{
    public static class BinaryService
    {
        public static string ConvertToBinary(string text)
        {
            StringBuilder binary = new StringBuilder();

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nBinary Conversion:");
            Console.WriteLine("--------------------------------");

            Console.ResetColor();

            foreach (char c in text)
            {
                string binaryChar =
                    Convert.ToString(c, 2).PadLeft(8, '0');

                Console.WriteLine($"{c} → {binaryChar}");

                binary.Append(binaryChar + " ");
            }

            return binary.ToString();
        }
    }
}