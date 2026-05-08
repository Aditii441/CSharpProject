using System;

namespace SecureCommunicationSimulator.Services
{
    public static class CaesarCipherService
    {
        public static string Encrypt(string text, int shift)
        {
            string result = "";

            Console.ForegroundColor = ConsoleColor.Yellow;

            Console.WriteLine("\nCharacter Transformations:");
            Console.WriteLine("--------------------------------");

            Console.ResetColor();

            foreach (char character in text)
            {
                if (char.IsLetter(character))
                {
                    char offset = char.IsUpper(character) ? 'A' : 'a';

                    char encryptedCharacter =
                        (char)(((character - offset + shift) % 26) + offset);

                    Console.WriteLine($"{character} → {encryptedCharacter}");

                    result += encryptedCharacter;
                }
                else
                {
                    Console.WriteLine($"{character} → {character}");

                    result += character;
                }
            }

            return result;
        }

        public static string Decrypt(string text, int shift)
        {
            string result = "";

            Console.ForegroundColor = ConsoleColor.Cyan;

            Console.WriteLine("\nDecrypting Message:");
            Console.WriteLine("--------------------------------");

            Console.ResetColor();

            foreach (char character in text)
            {
                if (char.IsLetter(character))
                {
                    char offset = char.IsUpper(character) ? 'A' : 'a';

                    char decryptedCharacter =
                        (char)(((character - offset - shift + 26) % 26) + offset);

                    Console.WriteLine($"{character} → {decryptedCharacter}");

                    result += decryptedCharacter;
                }
                else
                {
                    Console.WriteLine($"{character} → {character}");

                    result += character;
                }
            }

            return result;
        }
    }
}