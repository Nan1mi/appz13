using System;
using System.Collections.Generic;

namespace WebPageConstructor
{
    // Контейнер, який може містити інші блоки: кнопки, текст або інші контейнери
    public class ContainerBlock : IPageBlock
    {
        public string Name { get; private set; }
        public string ContainerType { get; set; }

        // Список вкладених блоків
        private readonly List<IPageBlock> _children = new List<IPageBlock>();

        public IReadOnlyList<IPageBlock> Children => _children.AsReadOnly();

        // Конструктор контейнера
        public ContainerBlock(string name, string containerType = "div")
        {
            Name = name;
            ContainerType = containerType;
        }

        // Додає новий блок до контейнера
        public void Add(IPageBlock block) => _children.Add(block);

        // Видаляє блок із контейнера
        public void Remove(IPageBlock block) => _children.Remove(block);

        // Виводить сам контейнер та всі його вкладені елементи
        public void Render(int depth = 0)
        {
            string pad = new string(' ', depth * 2);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"{pad}<{ContainerType} id=\"{Name}\">");
            Console.ResetColor();

            // Виклик відображення для кожного дочірнього елемента
            foreach (var child in _children)
                child.Render(depth + 1);

            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine($"{pad}</{ContainerType}>");
            Console.ResetColor();
        }

        // Створює повну копію контейнера разом із його вмістом
        public object Clone()
        {
            var clone = new ContainerBlock(Name + "_copy", ContainerType);
            foreach (var child in _children)
                clone.Add((IPageBlock)child.Clone());
            return clone;
        }
    }
}