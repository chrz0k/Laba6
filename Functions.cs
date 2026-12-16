namespace Laba6;

/// <summary>
/// Содержит делегаты, математические операции, расширяющие методы и вспомогательные функции.
/// </summary>
public static class Functions
{
    /// <summary>
    /// Делегат для выполнения арифметической операции над двумя целыми числами.
    /// </summary>
    /// <param name="a">Первое целое число.</param>
    /// <param name="b">Второе целое число.</param>
    /// <returns>Результат операции.</returns>
    public delegate int MathOperation(int a, int b);

    /// <summary>
    /// Вычисляет сумму двух целых чисел.
    /// </summary>
    /// <param name="a">Первое слагаемое.</param>
    /// <param name="b">Второе слагаемое.</param>
    /// <returns>Сумма двух чисел.</returns>
    public static int Sum(int a, int b)
    {
        return a + b;
    }

    /// <summary>
    /// Вычисляет разность двух целых чисел.
    /// </summary>
    /// <param name="a">Уменьшаемое.</param>
    /// <param name="b">Вычитаемое.</param>
    /// <returns>Разность двух чисел.</returns>
    public static int Diff(int a, int b)
    {
        return a - b;
    }

    /// <summary>
    /// Вычисляет произведение двух целых чисел.
    /// </summary>
    /// <param name="a">Первый множитель.</param>
    /// <param name="b">Второй множитель.</param>
    /// <returns>Произведение двух чисел.</returns>
    public static int Multiply(int a, int b)
    {
        return a * b;
    }

    /// <summary>
    /// Выполняет переданную математическую операцию над двумя целыми числами.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <param name="op">Делегат математической операции.</param>
    /// <returns>Результат выполнения операции.</returns>
    public static int Calculate(int a, int b, MathOperation op)
    {
        if (op == null)
        {
            throw new ArgumentNullException(nameof(op), "Операция не может быть null.");
        }

        return op(a, b);
    }

    /// <summary>
    /// Проверяет, является ли строка палиндромом.
    /// </summary>
    /// <param name="text">Проверяемая строка.</param>
    /// <returns>true, если строка является палиндромом; иначе false.</returns>
    public static bool IsPalindrome(this string text)
    {
        if (text == null)
        {
            throw new ArgumentNullException(nameof(text), "Строка не может быть null.");
        }

        for (int i = 0; i < text.Length / 2; i++)
        {
            if (text[i] != text[text.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Вычисляет сумму четных элементов списка целых чисел.
    /// </summary>
    /// <param name="numbers">Список целых чисел.</param>
    /// <returns>Сумма всех четных чисел списка.</returns>
    public static int SumEven(this List<int> numbers)
    {
        if (numbers == null)
        {
            throw new ArgumentNullException(nameof(numbers), "Список не может быть null.");
        }

        int sum = 0;
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
            {
                sum += number;
            }
        }

        return sum;
    }

    /// <summary>
    /// Вызывает мяуканье у каждого объекта из переданного набора.
    /// </summary>
    /// <param name="meowables">Коллекция мяукающих объектов.</param>
    public static void MakeAllMeow(IEnumerable<IMeowable> meowables)
    {
        if (meowables == null)
        {
            throw new ArgumentNullException(nameof(meowables), "Коллекция объектов не может быть null.");
        }

        foreach (IMeowable item in meowables)
        {
            item?.Meow();
        }
    }
}