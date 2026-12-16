using System.Xml.Linq;

namespace Laba6;

/// <summary>
/// Определяет объект, способный издавать звук мяуканья.
/// </summary>
public interface IMeowable
{
    /// <summary>
    /// Издает звук мяуканья.
    /// </summary>
    void Meow();
}

/// <summary>
/// Представляет кота, умеющего мяукать.
/// </summary>
public class Cat : IMeowable
{
    private string _name;

    /// <summary>
    /// Получает или задает имя кота.
    /// </summary>
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Имя кота не может быть пустым.", nameof(value));
            }
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Cat с указанным именем.
    /// </summary>
    /// <param name="name">Имя кота.</param>
    public Cat(string name)
    {
        _name = string.Empty;
        Name = name;
    }

    /// <summary>
    /// Выводит в консоль однократное мяуканье кота.
    /// </summary>
    public void Meow()
    {
        Console.WriteLine($"{_name}: мяу!");
    }

    /// <summary>
    /// Выводит в консоль мяуканье кота заданное количество раз.
    /// </summary>
    /// <param name="n">Количество повторений мяуканья.</param>
    public void Meow(int n)
    {
        if (n <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(n), "Количество мяуканий должно быть положительным числом.");
        }

        if (n == 1)
        {
            Meow();
            return;
        }

        Console.Write($"{_name}: мяу");
        for (int i = 1; i < n; i++)
        {
            Console.Write("-мяу");
        }
        Console.WriteLine("!");
    }

    /// <summary>
    /// Возвращает строковое представление кота.
    /// </summary>
    /// <returns>Строка в формате "кот: Имя".</returns>
    public override string ToString()
    {
        return $"кот: {_name}";
    }
}

/// <summary>
/// Произвольный класс злого кота, реализующий интерфейс мяуканья.
/// </summary>
public class AngryCat : IMeowable
{
    private string _name;

    /// <summary>
    /// Получает или задает модель робота.
    /// </summary>
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Имя злого кота не может быть пустым.", nameof(value));
            }
            _name = value.Trim();
        }
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса AngryCat.
    /// </summary>
    /// <param name="model">Название модели робота.</param>
    public AngryCat(string model)
    {
        _name = string.Empty;
        Name = model;
    }

    /// <summary>
    /// Издает электронное мяуканье.
    /// </summary>    }
    public void Meow()
    {
        Console.WriteLine($"Злой кот {_name}: МЯЯЯУ-ШШШ!");
    }
}

/// <summary>
/// Класс-обертка для подсчета количества вызовов метода Meow без изменения исходного объекта.
/// </summary>
public class MeowCounter : IMeowable
{
    private readonly IMeowable _meowable;
    private int _meowCount;

    /// <summary>
    /// Получает количество раз, которое объект мяукнул.
    /// </summary>
    public int MeowCount
    {
        get { return _meowCount; }
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса MeowCounter.
    /// </summary>
    /// <param name="meowable">Оборачиваемый мяукающий объект.</param>
    public MeowCounter(IMeowable meowable)
    {
        if (meowable == null)
        {
            throw new ArgumentNullException(nameof(meowable));
        }

        _meowable = meowable;
        _meowCount = 0;
    }

    /// <summary>
    /// Вызывает мяуканье у оборачиваемого объекта и увеличивает счетчик.
    /// </summary>
    public void Meow()
    {
        _meowCount++;
        _meowable.Meow();
    }
}