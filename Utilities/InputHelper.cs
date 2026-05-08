using System;

namespace SecureCommunicationSimulator.Utilities
{
    public static class InputHelper
    {
        public static string ReadMessage()
        {
            string? message;

            do
            {
                Console.Write("\nEnter your message: ");
                message = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(message))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Message cannot be empty!");
                    Console.ResetColor();
                }

            } while (string.IsNullOrWhiteSpace(message));

            return message;
        }

        public static int ReadShiftValue()
        {
            int shift;

            while (true)
            {
                Console.Write("\nEnter shift value (1-25): ");

                bool isValid = int.TryParse(Console.ReadLine(), out shift);

                if (isValid && shift >= 1 && shift <= 25)
                {
                    return shift;
                }

                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Invalid shift value! Enter between 1 and 25.");
                Console.ResetColor();
            }
        }
    }
}