namespace Laba6;

/// <summary>
/// Представляет книгу с названием, автором и годом издания.
/// </summary>
public class Book
{
    private string _title;
    private string _author;
    private int _year;

    /// <summary>
    /// Получает или задает название книги.
    /// </summary>
    public string Title
    {
        get { return _title; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Название книги не может быть пустым.", nameof(value));
            }
            _title = value.Trim();
        }
    }

    /// <summary>
    /// Получает или задает автора книги.
    /// </summary>
    public string Author
    {
        get { return _author; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Автор книги не может быть пустым.", nameof(value));
            }
            _author = value.Trim();
        }
    }

    /// <summary>
    /// Получает или задает год издания книги.
    /// </summary>
    public int Year
    {
        get { return _year; }
        set
        {
            if (value < 0 || value > DateTime.Now.Year)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Некорректный год издания.");
            }
            _year = value;
        }
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Book значениями по умолчанию.
    /// </summary>
    public Book()
    {
        _title = "Без названия";
        _author = "Неизвестен";
        _year = 0;
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Book с указанными параметрами.
    /// </summary>
    /// <param name="title">Название книги.</param>
    /// <param name="author">Автор книги.</param>
    /// <param name="year">Год издания.</param>
    public Book(string title, string author, int year)
    {
        _title = string.Empty;
        _author = string.Empty;
        Title = title;
        Author = author;
        Year = year;
    }

    /// <summary>
    /// Инициализирует новый экземпляр класса Book копированием существующего объекта.
    /// </summary>
    /// <param name="copyBook">Копируемый объект книги.</param>
    public Book(Book copyBook)
    {
        if (copyBook == null)
        {
            throw new ArgumentNullException(nameof(copyBook));
        }

        _title = copyBook._title;
        _author = copyBook._author;
        _year = copyBook._year;
    }
}