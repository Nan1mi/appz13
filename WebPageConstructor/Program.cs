using System;
using System.Collections.Generic;
using System.Text;

namespace WebPageConstructor
{
    class Program
    {
        private static readonly PageBuilder _builder = new PageBuilder();
        private static readonly PageDirector _director = new PageDirector(_builder);
        private static readonly List<Page> _saved = new List<Page>();

        // Точка входу в програму
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            bool running = true;
            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1": CreateLandingPage(); Pause(); break;
                    case "2": CreatePortfolioPage(); Pause(); break;
                    case "3": CreateBlogPage(); Pause(); break;
                    case "4": CreateCustomPage(); Pause(); break;
                    case "5": ClonePage(); Pause(); break;
                    case "6": ShowSavedPages(); break;
                    case "0": running = false; break;
                    default:
                        Warn("Невірний вибір. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("\nДо побачення!\n");
        }

        // Відображає головне меню в консолі
        static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("КОНСТРУКТОР СТОРІНОК САЙТУ");
            Console.WriteLine("1. Створити Landing Page");
            Console.WriteLine("2. Створити Portfolio Page");
            Console.WriteLine("3. Створити Blog Page");
            Console.WriteLine("4. Створити власну сторінку");
            Console.WriteLine("5. Клонувати сторінку");
            Console.WriteLine("6. Переглянути збережені сторінки");
            Console.WriteLine("0. Вихід");
            Console.ResetColor();
            Console.Write("Ваш вибір: ");
        }

        // Створює і зберігає Landing Page
        static void CreateLandingPage()
        {
            Info("=== Landing Page ===");
            Page p = _director.BuildLandingPage();
            p.Render();
            Save(p);
        }

        // Створює і зберігає сторінку-портфоліо
        static void CreatePortfolioPage()
        {
            Info("=== Portfolio Page ===");
            Page p = _director.BuildPortfolioPage();
            p.Render();
            Save(p);
        }

        // Створює і зберігає сторінку блогу
        static void CreateBlogPage()
        {
            Info("=== Blog Page ===");
            Page p = _director.BuildBlogPage();
            p.Render();
            Save(p);
        }

        // Дозволяє користувачу покроково зібрати власну сторінку
        static void CreateCustomPage()
        {
            Info("=== Створення власної сторінки ===");

            Console.Write("Назва сторінки: ");
            string title = ReadLine();

            Console.Write("Тема (light / dark / minimal): ");
            string theme = ReadLine();

            _builder.SetTitle(title).SetTheme(theme);

            bool adding = true;
            while (adding)
            {
                Console.WriteLine("\n  Додати блок:");
                Console.WriteLine("  1-Header  2-Navigation  3-Hero  4-Content  5-Image  6-Footer  0-Готово");
                Console.Write("  Вибір: ");

                switch (Console.ReadLine()?.Trim())
                {
                    case "1":
                        Console.Write("  Заголовок: "); string h = ReadLine();
                        Console.Write("  Підзаголовок: "); string sh = ReadLine();
                        _builder.AddHeader(h, sh);
                        break;
                    case "2":
                        Console.Write("  Пункти через кому: ");
                        _builder.AddNavigation(ReadLine().Split(','));
                        break;
                    case "3":
                        Console.Write("  Заголовок: "); string hh = ReadLine();
                        Console.Write("  Текст: "); string ht = ReadLine();
                        Console.Write("  Кнопка: "); string hb = ReadLine();
                        _builder.AddHeroSection(hh, ht, hb);
                        break;
                    case "4":
                        Console.Write("  Назва секції: "); string ct = ReadLine();
                        Console.Write("  Текст: "); string ctxt = ReadLine();
                        _builder.AddContentSection(ct, ctxt);
                        break;
                    case "5":
                        Console.Write("  Шлях до зображення: "); string src = ReadLine();
                        Console.Write("  Alt-текст: "); string alt = ReadLine();
                        _builder.AddImageSection(src, alt);
                        break;
                    case "6":
                        Console.Write("  Текст футера: ");
                        _builder.AddFooter(ReadLine());
                        break;
                    case "0":
                        adding = false;
                        break;
                    default:
                        Warn("  Невірний вибір блоку.");
                        break;
                }
            }

            Page page = _builder.Build();
            page.Render();
            Save(page);
        }

        // Робить копію вже існуючої сторінки
        static void ClonePage()
        {
            Info("=== Клонування сторінки ===");

            if (_saved.Count == 0)
            {
                Warn("Немає збережених сторінок. Спочатку створіть хоча б одну.");
                return;
            }

            PrintSavedList();
            Console.Write("Введіть індекс для клонування: ");

            if (int.TryParse(Console.ReadLine(), out int idx) && idx >= 0 && idx < _saved.Count)
            {
                Page original = _saved[idx];

                // копіювання усіх секцій
                Page clone = new Page
                {
                    Title = original.Title + " (клон)",
                    Theme = original.Theme
                };
                foreach (var section in original.Sections)
                    clone.AddSection((IPageBlock)section.Clone());

                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"\nОригінал : {original.Title}");
                Console.WriteLine($"Клон     : {clone.Title}");
                Console.ResetColor();

                clone.Render();
                Save(clone);
            }
            else
            {
                Warn("Невірний індекс.");
            }
        }

        // Відображає всі створені та збережені сторінки
        static void ShowSavedPages()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("=== Збережені сторінки ===\n");
            Console.ResetColor();

            if (_saved.Count == 0)
                Console.WriteLine("  Сторінок ще немає.");
            else
                PrintSavedList();

            Console.WriteLine("\nНатисніть Enter для повернення...");
            Console.ReadLine();
        }

        // Зберігає нову сторінку до списку
        static void Save(Page p)
        {
            _saved.Add(p);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✓ Сторінку збережено (індекс: {_saved.Count - 1})");
            Console.ResetColor();
        }

        // Друкує перелік збережених сторінок
        static void PrintSavedList()
        {
            for (int i = 0; i < _saved.Count; i++)
                Console.WriteLine(
                    $"  {i}. \"{_saved[i].Title}\"" +
                    $"  (тема: {_saved[i].Theme}," +
                    $"  секцій: {_saved[i].Sections.Count})");
        }

        // Виводить повідомлення зеленим кольором
        static void Info(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n{msg}");
            Console.ResetColor();
        }

        // Виводить помилку червоним кольором
        static void Warn(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n{msg}");
            Console.ResetColor();
        }

        // Призупиняє програму до натискання Enter
        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter для продовження...");
            Console.ReadLine();
        }

        // метод для зчитування рядка з консолі
        static string ReadLine() => Console.ReadLine() ?? "";
    }
}