using System.Xml.Linq;

namespace Laba6;

/// <summary>
/// Главный класс консольного приложения для демонстрации выполнения лабораторной работы №6.
/// </summary>
internal class Program
{
    /// <summary>
    /// Приостанавливает выполнение программы до нажатия любой клавиши.
    /// </summary>
    public static void Pause()
    {
        Console.WriteLine("============================");
        Console.Write("Нажмите любую кнопку для продолжения...");
        Console.ReadKey();
    }

    /// <summary>
    /// Точка входа в программу.
    /// </summary>
    static void Main(string[] args)
    {
        Validator validator = new Validator();

        int choice = 1;
        while (choice != 0)
        {
            Console.Clear();
            Console.WriteLine("=== Лабораторная работа №6 ===");
            Console.WriteLine(" 0) Выход из программы");

            Console.WriteLine("\n --- Калькулятор ---");
            Console.WriteLine(" 1) 1.1 Базовый делегат");
            Console.WriteLine(" 2) 1.2 Делегат как параметр");

            Console.WriteLine("\n --- Расширяющие методы ---");
            Console.WriteLine(" 3) 2.1 Палиндром");
            Console.WriteLine(" 4) 2.2 Сумма четных в списке");

            Console.WriteLine("\n --- Анонимные типы ---");
            Console.WriteLine(" 5) 3.1 Анонимный тип из объекта");
            Console.WriteLine(" 6) 3.2 Массив анонимных типов");

            Console.WriteLine("\n --- Кот ---");
            Console.WriteLine(" 7) 4.1 Кот мяукает");
            Console.WriteLine(" 8) 4.2 Интерфейс Мяуканье");
            Console.WriteLine(" 9) 4.3 Количество мяуканий");

            Console.WriteLine("\n --- Дроби ---");
            Console.WriteLine(" 10) 5.1 Операции с дробями и выражение");
            Console.WriteLine(" 11) 5.2 Сравнение дробей");
            Console.WriteLine(" 12) 5.3 Клонирование дроби");
            Console.WriteLine(" 13) 5.4 Кэширование вещественного значения");

            Console.WriteLine("============================");
            choice = validator.ReadInt("Выберите пункт: ", 0, 13);
            Console.WriteLine("============================");

            try
            {
                switch (choice)
                {
                    case 1:
                        {
                            int a = validator.ReadInt("Введите первое число: ");
                            int b = validator.ReadInt("Введите второе число: ");
                            Console.WriteLine();

                            Functions.MathOperation sum = Functions.Sum;
                            Console.WriteLine($"Их сумма: {sum(a, b)}");

                            Functions.MathOperation diff = Functions.Diff;
                            Console.WriteLine($"Их разность: {diff(a, b)}");

                            Functions.MathOperation multiply = Functions.Multiply;
                            Console.WriteLine($"Их произведение: {multiply(a, b)}");

                            Pause();
                            break;
                        }

                    case 2:
                        {
                            int a = validator.ReadInt("Введите первое число: ");
                            int b = validator.ReadInt("Введите второе число: ");
                            Console.WriteLine();

                            Console.WriteLine($"Их сумма: {Functions.Calculate(a, b, Functions.Sum)}");
                            Console.WriteLine($"Их разность: {Functions.Calculate(a, b, Functions.Diff)}");
                            Console.WriteLine($"Их произведение: {Functions.Calculate(a, b, Functions.Multiply)}");

                            Pause();
                            break;
                        }

                    case 3:
                        {
                            string text = validator.ReadString("Введите строку: ");
                            Console.WriteLine();

                            if (text.IsPalindrome())
                            {
                                Console.WriteLine("Данная строка является палиндромом.");
                            }
                            else
                            {
                                Console.WriteLine("Данная строка не является палиндромом.");
                            }

                            Pause();
                            break;
                        }

                    case 4:
                        {
                            List<int> numbers = new List<int>();
                            int count = validator.ReadInt("Введите кол-во чисел: ", 1, 100);
                            Console.WriteLine("\nВарианты заполнения списка:");
                            Console.WriteLine(" 1) с клавиатуры");
                            Console.WriteLine(" 2) рандом");
                            int pick = validator.ReadInt("Выберите способ заполнения: ", 1, 2);

                            if (pick == 1)
                            {
                                for (int i = 0; i < count; i++)
                                {
                                    numbers.Add(validator.ReadInt($"Введите {i + 1}-е число: "));
                                }
                            }
                            else
                            {
                                Random rnd = new Random();
                                for (int i = 0; i < count; i++)
                                {
                                    numbers.Add(rnd.Next(-100, 101));
                                }
                            }

                            Console.WriteLine("\nПолучившийся список:");
                            foreach (int i in numbers)
                            {
                                Console.Write($"{i} ");
                            }

                            Console.WriteLine($"\n\nСумма четных чисел = {numbers.SumEven()}");

                            Pause();
                            break;
                        }

                    case 5:
                        {
                            Book book = new Book("Интерстеллар", "Кристофер Нолан", 2014);
                            var shortBook = new { book.Title, book.Author };

                            Console.WriteLine($"Название: {shortBook.Title}, Автор: {shortBook.Author}");

                            Pause();
                            break;
                        }

                    case 6:
                        {
                            Random rnd = new Random();
                            var points = new[]
                            {
                            new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                            new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                            new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                            new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) },
                            new { X = rnd.Next(1, 100), Y = rnd.Next(1, 100) }
                            };

                            int count = 0;
                            foreach (var item in points)
                            {
                                count++;
                                Console.WriteLine($"{count}-я координата: X = {item.X}, Y = {item.Y}");
                            }

                            Pause();
                            break;
                        }

                    case 7:
                        {
                            Cat cat = new Cat("Барсик");
                            Console.WriteLine(cat);
                            cat.Meow();
                            cat.Meow(3);

                            Pause();
                            break;
                        }

                    case 8:
                        {
                            List<IMeowable> zoo = new List<IMeowable>
                            {
                            new Cat("Барсик"),
                            new Cat("Мурзик"),
                            new AngryCat("Люцифер")
                            };

                            Console.WriteLine("Вызываем мяуканье у всех объектов списка:");
                            Functions.MakeAllMeow(zoo);

                            Pause();
                            break;
                        }

                    case 9:
                        {
                            Cat barsik = new Cat("Барсик");
                            MeowCounter counter = new MeowCounter(barsik);

                            List<IMeowable> list = new List<IMeowable>
                            {
                            counter,
                            counter,
                            new Cat("Рыжик"),
                            counter
                            };

                            Functions.MakeAllMeow(list);
                            counter.Meow();
                            counter.Meow();

                            Console.WriteLine($"\nКот {barsik.Name} мяукал {counter.MeowCount} раз(а).");

                            Pause();
                            break;
                        }

                    case 10:
                        {
                            Fraction f1 = new Fraction(1, 3);
                            Fraction f2 = new Fraction(2, 3);
                            Fraction f3 = new Fraction(1, 2);

                            Console.WriteLine($"Исходные дроби: f1 = {f1}, f2 = {f2}, f3 = {f3}");
                            Console.WriteLine($"{f1} + {f2} = {f1 + f2}");
                            Console.WriteLine($"{f1} - {f2} = {f1 - f2}");
                            Console.WriteLine($"{f1} * {f2} = {f1 * f2}");
                            Console.WriteLine($"{f1} / {f2} = {f1 / f2}");
                            Console.WriteLine($"{f1} + 2 = {f1 + 2}");
                            Console.WriteLine($"{f3} - 5 = {f3 - 5}");

                            Fraction exprResult = (f1 + f2) / f3 - 5;
                            Console.WriteLine($"\nВычисление (f1 + f2) / f3 - 5: ({f1} + {f2}) / {f3} - 5 = {exprResult}");

                            Pause();
                            break;
                        }

                    case 11:
                        {
                            Fraction f1 = new Fraction(2, 4);
                            Fraction f2 = new Fraction(-1, -2);
                            Fraction f3 = new Fraction(3, 5);

                            Console.WriteLine($"f1 = {f1}, f2 = {f2}, f3 = {f3}");
                            Console.WriteLine($"f1.Equals(f2): {f1.Equals(f2)}");
                            Console.WriteLine($"f1.Equals(f3): {f1.Equals(f3)}");

                            Pause();
                            break;
                        }

                    case 12:
                        {
                            Fraction original = new Fraction(3, 7);
                            Fraction clone = (Fraction)original.Clone();

                            Console.WriteLine($"Оригинал: {original}");
                            Console.WriteLine($"Клон:     {clone}");
                            Console.WriteLine($"Равны по значению (Equals): {original.Equals(clone)}");
                            Console.WriteLine($"Одна и та же ссылка (ReferenceEquals): {ReferenceEquals(original, clone)}");

                            Pause();
                            break;
                        }

                    case 13:
                        {
                            CachedFraction cf = new CachedFraction(1, 4);
                            Console.WriteLine($"Дробь: {cf}");
                            Console.WriteLine($"1-й вызов GetDoubleValue(): {cf.GetDoubleValue()}");
                            Console.WriteLine($"2-й вызов GetDoubleValue(): {cf.GetDoubleValue()}");

                            Console.WriteLine("\nМеняем числитель на 3...");
                            cf.SetNumerator(3);
                            Console.WriteLine($"Дробь: {cf}");
                            Console.WriteLine($"1-й вызов после изменения: {cf.GetDoubleValue()}");
                            Console.WriteLine($"2-й вызов после изменения: {cf.GetDoubleValue()}");

                            Pause();
                            break;
                        }

                    case 0:
                        Console.WriteLine("Выход из программы.");
                        break;
                }
            } 
            catch (Exception ex) 
            { 
                Console.WriteLine($"Ошибка: {ex.Message}"); 
                Pause(); 
            }
        }
    }
}