namespace WebPageConstructor
{
    // Інтерфейс, який покроково збирає сторінку
    public interface IPageBuilder
    {
        // Встановлює загальні властивості сторінки
        IPageBuilder SetTitle(string title);
        IPageBuilder SetTheme(string theme);

        // Додає стандартні блоки
        IPageBuilder AddHeader(string title, string subtitle = "");
        IPageBuilder AddNavigation(params string[] items);
        IPageBuilder AddHeroSection(string heading, string text, string buttonLabel);
        IPageBuilder AddContentSection(string sectionTitle, string text);
        IPageBuilder AddImageSection(string src, string alt);
        IPageBuilder AddFooter(string text);

        // Додає власний довільний блок
        IPageBuilder AddCustomBlock(IPageBlock block);
        // Повертає остаточно зібрану сторінку
        Page Build();
    }
}