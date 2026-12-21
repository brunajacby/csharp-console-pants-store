using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace UFCD5413_ProjetoFinal01_04_BrunaGama.Validation
{
    internal class F05_InputValidator_Bruna
    {
        public static string SanitizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return string.Empty;
            }

            input = input.Trim();

            input = Regex.Replace(input, @"\s+", " ");

            return input;

        }

        private static string ReadLineUnicode()
        {

            StringBuilder input = new();

            while (true)
            {

                ConsoleKeyInfo tecla = Console.ReadKey(intercept: true);

                if (tecla.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return input.ToString();
                }

                if (tecla.Key == ConsoleKey.Backspace)
                {
                    if (input.Length > 0)
                    {

                        input.Length--;
                        Console.Write("\b \b");
                    }
                    continue;
                }

                if (!char.IsControl(tecla.KeyChar))
                {
                    input.Append(tecla.KeyChar);
                    Console.Write(tecla.KeyChar);
                }

            }

        }

        public static string GetAndValidateRequiredString(
            string requestedMessage,
            int maxLength,
            int minLength = 3)
        {
            while (true)
            {

                Console.Write(requestedMessage);

                string input = ReadLineUnicode() ?? string.Empty;

                input = SanitizeText(input);

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("Não inseriu qualquer valor!");
                    continue;
                }

                if (input.Length > maxLength)
                {
                    Console.WriteLine($"O valor não pode ter mais do que "
                        + $"{maxLength} caracteres!");
                    continue;
                }

                if (input.Length < minLength)
                {
                    Console.WriteLine($"O valor não pode ter menos do que "
                        + $"{minLength} caracteres!");
                    continue;
                }

                return input;

            }

        }

        public static int GetAndValidateNonNegativeInteger(string requestedMessage)
        {

            while (true)
            {

                Console.Write(requestedMessage);

                string input = Console.ReadLine() ?? string.Empty;
                input = SanitizeText(input);

                if (int.TryParse(input, out int value))
                {

                    if (value >= 0)
                    {
                        return value;
                    }
                    else
                    {
                        Console.WriteLine("O valor inserido deve ser superior a zero!");
                    }

                }
                else
                {
                    Console.WriteLine("Não inseriu um valor numérico inteiro!");
                }

            }

        }

        public static float GetAndValidateNonNegativeFloat(string requestedMessage)
        {

            while (true)
            {

                Console.Write(requestedMessage);

                string input = Console.ReadLine() ?? string.Empty;
                input = SanitizeText(input);

                input = input.Replace(",", ".");

                if (float.TryParse(input, NumberStyles.Float,
                    CultureInfo.InvariantCulture, out float value))
                {

                    if (!float.IsNaN(value) && !float.IsInfinity(value) && value >= 0)
                    {
                        return value;
                    }
                    else
                    {
                        Console.WriteLine("O valor inserido deve ser numérico, "
                            + "superior a zero "
                            + "e diferente de infinito!");
                    }

                }
                else
                {
                    Console.WriteLine("Não inseriu um valor numérico decimal.");
                }

            }

        }

    }
}