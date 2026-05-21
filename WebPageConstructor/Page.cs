using System;
using System.Collections.Generic;

namespace WebPageConstructor
{
    // Клас, що представляє готову веб-сторінкову структуру
    public class Page
    {
        public string Title { get; set; } = "Untitled";
        public string Theme { get; set; } = "light";
        // Список головних секцій сторінки
        private readonly List<IPageBlock> _sections = new List<IPageBlock>();
        public IReadOnlyList<IPageBlock> Sections => _sections.AsReadOnly();
        // Додає нову секцію на сторінку
        public void AddSection(IPageBlock block) => _sections.Add(block);

        // Виводить всю сторінку в консоль
        public void Render()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            // Прибрали зайвий пробіл на початку
            Console.WriteLine($"Сторінка : {Title}");
            Console.WriteLine($"Тема     : {Theme}");
            Console.ResetColor();

            Console.WriteLine(); 

            // Відображення кожної секції по черзі
            foreach (var section in _sections)
                section.Render(0);
        }
    }
}