namespace Laba6;

/// <summary>
/// Интерфейс для получения вещественного значения дроби и изменения ее числителя и знаменателя.
/// </summary>
public interface IFraction
{
    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    double GetDoubleValue();

    /// <summary>
    /// Устанавливает новое значение числителя.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    void SetNumerator(int numerator);

    /// <summary>
    /// Устанавливает новое значение знаменателя.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    void SetDenominator(int denominator);
}

/// <summary>
/// Представляет обыкновенную дробь с числителем и положительным знаменателем.
/// </summary>
public class Fraction : ICloneable, IFraction
{
    private int _numerator;
    private int _denominator;

    /// <summary>
    /// Получает числитель дроби.
    /// </summary>
    public int Numerator
    {
        get { return _numerator; }
    }

    /// <summary>
    /// Получает знаменатель дроби.
    /// </summary>
    public int Denominator
    {
        get { return _denominator; }
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Fraction.
    /// </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби.</param>
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
        }

        if (denominator < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        int gcd = GetGcd(Math.Abs(numerator), denominator);
        _numerator = numerator / gcd;
        _denominator = denominator / gcd;
    }

    /// <summary>
    /// Находит наибольший общий делитель двух целых чисел.
    /// </summary>
    /// <param name="a">Первое число.</param>
    /// <param name="b">Второе число.</param>
    /// <returns>Наибольший общий делитель.</returns>
    private static int GetGcd(int a, int b)
    {
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a == 0 ? 1 : a;
    }

    /// <summary>
    /// Складывает две дроби.
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns>Новая дробь, являющаяся суммой двух дробей.</returns>
    public static Fraction operator +(Fraction f1, Fraction f2)
    {
        ArgumentNullException.ThrowIfNull(f1);
        ArgumentNullException.ThrowIfNull(f2);
        return new Fraction(f1._numerator * f2._denominator + f2._numerator * f1._denominator,
                            f1._denominator * f2._denominator);
    }

    /// <summary>
    /// Складывает дробь и целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="number">Целое число.</param>
    /// <returns>Новая дробь, являющаяся суммой.</returns>
    public static Fraction operator +(Fraction f, int number)
    {
        ArgumentNullException.ThrowIfNull(f);
        return new Fraction(f._numerator + number * f._denominator, f._denominator);
    }

    /// <summary>
    /// Складывает целое число и дробь.
    /// </summary>
    /// <param name="number">Целое число.</param>
    /// <param name="f">Дробь.</param>
    /// <returns>Новая дробь, являющаяся суммой.</returns>
    public static Fraction operator +(int number, Fraction f)
    {
        return f + number;
    }

    /// <summary>
    /// Вычитает вторую дробь из первой.
    /// </summary>
    /// <param name="f1">Уменьшаемая дробь.</param>
    /// <param name="f2">Вычитаемая дробь.</param>
    /// <returns>Новая дробь, являющаяся разностью.</returns>
    public static Fraction operator -(Fraction f1, Fraction f2)
    {
        ArgumentNullException.ThrowIfNull(f1);
        ArgumentNullException.ThrowIfNull(f2);
        return new Fraction(f1._numerator * f2._denominator - f2._numerator * f1._denominator,
                            f1._denominator * f2._denominator);
    }

    /// <summary>
    /// Вычитает целое число из дроби.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="number">Целое число.</param>
    /// <returns>Новая дробь, являющаяся разностью.</returns>
    public static Fraction operator -(Fraction f, int number)
    {
        ArgumentNullException.ThrowIfNull(f);
        return new Fraction(f._numerator - number * f._denominator, f._denominator);
    }

    /// <summary>
    /// Вычитает дробь из целого числа.
    /// </summary>
    /// <param name="number">Целое число.</param>
    /// <param name="f">Дробь.</param>
    /// <returns>Новая дробь, являющаяся разностью.</returns>
    public static Fraction operator -(int number, Fraction f)
    {
        ArgumentNullException.ThrowIfNull(f);
        return new Fraction(number * f._denominator - f._numerator, f._denominator);
    }

    /// <summary>
    /// Умножает две дроби.
    /// </summary>
    /// <param name="f1">Первая дробь.</param>
    /// <param name="f2">Вторая дробь.</param>
    /// <returns>Новая дробь, являющаяся произведением.</returns>
    public static Fraction operator *(Fraction f1, Fraction f2)
    {
        ArgumentNullException.ThrowIfNull(f1);
        ArgumentNullException.ThrowIfNull(f2);
        return new Fraction(f1._numerator * f2._numerator, f1._denominator * f2._denominator);
    }

    /// <summary>
    /// Умножает дробь на целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="number">Целое число.</param>
    /// <returns>Новая дробь, являющаяся произведением.</returns>
    public static Fraction operator *(Fraction f, int number)
    {
        ArgumentNullException.ThrowIfNull(f);
        return new Fraction(f._numerator * number, f._denominator);
    }

    /// <summary>
    /// Умножает целое число на дробь.
    /// </summary>
    /// <param name="number">Целое число.</param>
    /// <param name="f">Дробь.</param>
    /// <returns>Новая дробь, являющаяся произведением.</returns>
    public static Fraction operator *(int number, Fraction f)
    {
        return f * number;
    }

    /// <summary>
    /// Делит первую дробь на вторую.
    /// </summary>
    /// <param name="f1">Делимая дробь.</param>
    /// <param name="f2">Дробь-делитель.</param>
    /// <returns>Новая дробь, являющаяся частным.</returns>
    public static Fraction operator /(Fraction f1, Fraction f2)
    {
        ArgumentNullException.ThrowIfNull(f1);
        ArgumentNullException.ThrowIfNull(f2);
        if (f2._numerator == 0)
        {
            throw new DivideByZeroException("Деление на нулевую дробь невозможно.");
        }
        return new Fraction(f1._numerator * f2._denominator, f1._denominator * f2._numerator);
    }

    /// <summary>
    /// Делит дробь на целое число.
    /// </summary>
    /// <param name="f">Дробь.</param>
    /// <param name="number">Целое число.</param>
    /// <returns>Новая дробь, являющаяся частным.</returns>
    public static Fraction operator /(Fraction f, int number)
    {
        ArgumentNullException.ThrowIfNull(f);
        if (number == 0)
        {
            throw new DivideByZeroException("Деление на ноль невозможно.");
        }
        return new Fraction(f._numerator, f._denominator * number);
    }

    /// <summary>
    /// Делит целое число на дробь.
    /// </summary>
    /// <param name="number">Целое число.</param>
    /// <param name="f">Дробь.</param>
    /// <returns>Новая дробь, являющаяся частным.</returns>
    public static Fraction operator /(int number, Fraction f)
    {
        ArgumentNullException.ThrowIfNull(f);
        if (f._numerator == 0)
        {
            throw new DivideByZeroException("Деление на нулевую дробь невозможно.");
        }
        return new Fraction(number * f._denominator, f._numerator);
    }

    /// <summary>
    /// Возвращает вещественное значение дроби.
    /// </summary>
    /// <returns>Результат деления числителя на знаменатель.</returns>
    public virtual double GetDoubleValue()
    {
        return (double)_numerator / _denominator;
    }

    /// <summary>
    /// Устанавливает новое значение числителя и сокращает дробь.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public virtual void SetNumerator(int numerator)
    {
        int gcd = GetGcd(Math.Abs(numerator), _denominator);
        _numerator = numerator / gcd;
        _denominator /= gcd;
    }

    /// <summary>
    /// Устанавливает новое значение знаменателя и сокращает дробь.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public virtual void SetDenominator(int denominator)
    {
        if (denominator == 0)
        {
            throw new ArgumentException("Знаменатель не может быть равен нулю.", nameof(denominator));
        }

        if (denominator < 0)
        {
            _numerator = -_numerator;
            denominator = -denominator;
        }

        int gcd = GetGcd(Math.Abs(_numerator), denominator);
        _numerator /= gcd;
        _denominator = denominator / gcd;
    }

    /// <summary>
    /// Возвращает строковое представление дроби.
    /// </summary>
    /// <returns>Строка в формате "числитель/знаменатель".</returns>
    public override string ToString()
    {
        return $"{_numerator}/{_denominator}";
    }

    /// <summary>
    /// Сравнивает текущую дробь с другим объектом по состоянию.
    /// </summary>
    /// <param name="obj">Сравниваемый объект.</param>
    /// <returns>true, если числители и знаменатели дробей равны; иначе false.</returns>
    public override bool Equals(object? obj)
    {
        if (obj is Fraction other)
        {
            return _numerator == other._numerator && _denominator == other._denominator;
        }
        return false;
    }

    /// <summary>
    /// Возвращает хэш-код текущей дроби.
    /// </summary>
    /// <returns>Хэш-код объекта.</returns>
    public override int GetHashCode()
    {
        return HashCode.Combine(_numerator, _denominator);
    }

    /// <summary>
    /// Создает копию текущей дроби.
    /// </summary>
    /// <returns>Новый объект дроби с теми же значениями полей.</returns>
    public object Clone()
    {
        return new Fraction(_numerator, _denominator);
    }
}

/// <summary>
/// Версия дроби с кэшированием вещественного значения.
/// </summary>
public class CachedFraction : Fraction
{
    private double? _cachedDoubleValue;

    /// <summary>
    /// Инициализирует новый экземпляр класса CachedFraction.
    /// </summary>
    /// <param name="numerator">Числитель дроби.</param>
    /// <param name="denominator">Знаменатель дроби.</param>
    public CachedFraction(int numerator, int denominator) : base(numerator, denominator)
    {
        _cachedDoubleValue = null;
    }

    /// <summary>
    /// Возвращает вещественное значение дроби, используя кэш при повторных вызовах.
    /// </summary>
    /// <returns>Вещественное значение дроби.</returns>
    public override double GetDoubleValue()
    {
        if (_cachedDoubleValue == null)
        {
            Console.WriteLine("[Вычисление вещественного значения и сохранение в кэш...]");
            _cachedDoubleValue = base.GetDoubleValue();
        }
        else
        {
            Console.WriteLine("[Значение получено из кэша]");
        }

        return _cachedDoubleValue.Value;
    }

    /// <summary>
    /// Устанавливает новый числитель и сбрасывает кэш.
    /// </summary>
    /// <param name="numerator">Новый числитель.</param>
    public override void SetNumerator(int numerator)
    {
        base.SetNumerator(numerator);
        _cachedDoubleValue = null;
    }

    /// <summary>
    /// Устанавливает новый знаменатель и сбрасывает кэш.
    /// </summary>
    /// <param name="denominator">Новый знаменатель.</param>
    public override void SetDenominator(int denominator)
    {
        base.SetDenominator(denominator);
        _cachedDoubleValue = null;
    }
}