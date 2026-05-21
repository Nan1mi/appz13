using System;

namespace WebPageConstructor
{
    // Текстовий блок сторінки
    public class TextBlock : IPageBlock
    {
        public string Name { get; private set; }
        public string Content { get; set; }

        // Конструктор текстового блоку
        public TextBlock(string name, string content)
        {
            Name = name;
            Content = content;
        }

        // Виводить блок у консоль
        public void Render(int depth = 0)
        {
            string pad = new string(' ', depth * 2);
            Console.WriteLine($"{pad}[TextBlock: {Name}] \"{Content}\"");
        }

        // Створює копію блоку
        public object Clone() => new TextBlock(Name + "_copy", Content);
    }

    // Блок із зображенням
    public class ImageBlock : IPageBlock
    {
        public string Name { get; private set; }
        public string Src { get; set; }
        public string Alt { get; set; }

        // Конструктор блоку зображення
        public ImageBlock(string name, string src, string alt)
        {
            Name = name;
            Src = src;
            Alt = alt;
        }

        // Виводить зображення у консоль
        public void Render(int depth = 0)
        {
            string pad = new string(' ', depth * 2);
            Console.WriteLine($"{pad}[ImageBlock: {Name}] src=\"{Src}\" alt=\"{Alt}\"");
        }

        // Створює копію блоку
        public object Clone() => new ImageBlock(Name + "_copy", Src, Alt);
    }

    // Блок кнопки
    public class ButtonBlock : IPageBlock
    {
        public string Name { get; private set; }
        public string Label { get; set; }
        public string Action { get; set; }

        // Конструктор кнопки
        public ButtonBlock(string name, string label, string action)
        {
            Name = name;
            Label = label;
            Action = action;
        }

        // Виводить кнопку у консоль
        public void Render(int depth = 0)
        {
            string pad = new string(' ', depth * 2);
            Console.WriteLine($"{pad}[ButtonBlock: {Name}] Label=\"{Label}\" Action=\"{Action}\"");
        }

        // Створює копію кнопки
        public object Clone() => new ButtonBlock(Name + "_copy", Label, Action);
    }

    // Блок заголовка сторінки
    public class HeaderBlock : IPageBlock
    {
        public string Name { get; private set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }

        // Конструктор заголовка
        public HeaderBlock(string name, string title, string subtitle = "")
        {
            Name = name;
            Title = title;
            Subtitle = subtitle;
        }

        // Виводить заголовок у консоль
        public void Render(int depth = 0)
        {
            string pad = new string(' ', depth * 2);
            string sub = string.IsNullOrEmpty(Subtitle) ? "" : $" | \"{Subtitle}\"";
            Console.WriteLine($"{pad}[HeaderBlock: {Name}] \"{Title}\"{sub}");
        }

        // Створює копію заголовка
        public object Clone() => new HeaderBlock(Name + "_copy", Title, Subtitle);
    }
}