using System.Globalization;

namespace FitnessClubSystem.UI;

public static class InputHelper
{
    public static string ReadNonEmptyString(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            PrintError("Поле не может быть пустым. Попробуйте снова.");
        }
    }

    public static int ReadInt(string prompt, int minValue = int.MinValue, int maxValue = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int result) && result >= minValue && result <= maxValue)
                return result;

            PrintError($"Введите целое число от {minValue} до {maxValue}.");
        }
    }

    public static int? ReadOptionalPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
                return null;

            if (int.TryParse(input, out int result) && result > 0)
                return result;

            PrintError("Введите целое число больше 0 или оставьте строку пустой для безлимита.");
        }
    }

    public static decimal ReadDecimal(string prompt, decimal minValue = 0)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine()?.Replace(',', '.');

            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal result)
                && result >= minValue)
            {
                return result;
            }

            PrintError($"Введите корректное число (не меньше {minValue}).");
        }
    }

    public static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    public static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"Ошибка: {message}");
        Console.ResetColor();
    }

    public static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }
}
