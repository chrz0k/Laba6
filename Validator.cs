namespace Laba6;

/// <summary>
/// Предоставляет методы для безопасного считывания и проверки пользовательского ввода с консоли.
/// </summary>
internal class Validator
{
    /// <summary>
    /// Считывает целое число с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенное целое число.</returns>
    public int ReadInt(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (int.TryParse(inputString, out int result))
            {
                return result;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает целое число с консоли в заданном диапазоне.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <param name="min">Минимальное допустимое значение.</param>
    /// <param name="max">Максимальное допустимое значение.</param>
    /// <returns>Введенное целое число из указанного диапазона.</returns>
    public int ReadInt(string prompt, int min, int max)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (int.TryParse(inputString, out int result))
            {
                if (result >= min && result <= max)
                {
                    return result;
                }
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает вещественное число с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенное вещественное число.</returns>
    public double ReadDouble(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (double.TryParse(inputString, out double result))
            {
                return result;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает вещественное число с консоли в заданном диапазоне.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <param name="min">Минимальное допустимое значение.</param>
    /// <param name="max">Максимальное допустимое значение.</param>
    /// <returns>Введенное вещественное число из указанного диапазона.</returns>
    public double ReadDouble(string prompt, double min, double max)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (double.TryParse(inputString, out double result))
            {
                if (result >= min && result <= max)
                {
                    return result;
                }
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает один символ с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенный символ.</returns>
    public char ReadChar(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (char.TryParse(inputString, out char result))
            {
                return result;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает десятичное число высокой точности с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенное число типа decimal.</returns>
    public decimal ReadDecimal(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (decimal.TryParse(inputString, out decimal result))
            {
                return result;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает дату с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенная дата.</returns>
    public DateTime ReadDate(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine();
            if (DateTime.TryParse(inputString, out DateTime result))
            {
                return result;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }

    /// <summary>
    /// Считывает непустую строку с консоли.
    /// </summary>
    /// <param name="prompt">Текст приглашения для ввода.</param>
    /// <returns>Введенная непустая строка.</returns>
    public string ReadString(string prompt)
    {
        Console.Write(prompt);
        while (true)
        {
            string? inputString = Console.ReadLine()?.Trim();
            if (!string.IsNullOrEmpty(inputString))
            {
                return inputString;
            }

            Console.WriteLine("Ошибка!");
            Console.Write(prompt);
        }
    }
}