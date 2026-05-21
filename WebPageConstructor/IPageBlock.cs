using System;

namespace WebPageConstructor
{
    // Спільний інтерфейс для всіх елементів сторінки
    public interface IPageBlock : ICloneable
    {
        // Назва або ідентифікатор блоку
        string Name { get; }
        // Метод для виведення блоку на екран
        void Render(int depth = 0);
    }
}