namespace WebPageConstructor
{
    // Клас, який реалізує кроки створення веб-сторінки
    public class PageBuilder : IPageBuilder
    {
        private Page _page = new Page();
        private int _seq = 0;

        // Генерує унікальний ідентифікатор для кожного нового блоку
        private string Id(string prefix) => $"{prefix}_{++_seq}";

        // Встановлює заголовок сторінки
        public IPageBuilder SetTitle(string title) { _page.Title = title; return this; }

        // Встановлює візуальну тему
        public IPageBuilder SetTheme(string theme) { _page.Theme = theme; return this; }

        // Додає блок Header
        public IPageBuilder AddHeader(string title, string subtitle = "")
        {
            var c = new ContainerBlock(Id("header"), "header");
            c.Add(new HeaderBlock(Id("h1"), title, subtitle));
            _page.AddSection(c);
            return this;
        }

        // Додає навігаційне меню
        public IPageBuilder AddNavigation(params string[] items)
        {
            var nav = new ContainerBlock(Id("nav"), "nav");
            foreach (var item in items)
            {
                string label = item.Trim();
                nav.Add(new ButtonBlock(Id("nav_link"), label, $"#{label.ToLower()}"));
            }
            _page.AddSection(nav);
            return this;
        }

        // Додає головний рекламний банер (Hero)
        public IPageBuilder AddHeroSection(string heading, string text, string buttonLabel)
        {
            var hero = new ContainerBlock(Id("hero"), "section");
            hero.Add(new HeaderBlock(Id("hero_h"), heading));
            hero.Add(new TextBlock(Id("hero_p"), text));
            // Було "hero-btn", стало "hero_btn"
            hero.Add(new ButtonBlock(Id("hero_btn"), buttonLabel, "#cta"));
            _page.AddSection(hero);
            return this;
        }

        // Додає секцію з текстом
        public IPageBuilder AddContentSection(string sectionTitle, string text)
        {
            var sec = new ContainerBlock(Id("content"), "section");
            sec.Add(new HeaderBlock(Id("sec_h"), sectionTitle));
            sec.Add(new TextBlock(Id("sec_p"), text));
            _page.AddSection(sec);
            return this;
        }

        // Додає секцію для зображення
        public IPageBuilder AddImageSection(string src, string alt)
        {
            var sec = new ContainerBlock(Id("img_section"), "section");
            sec.Add(new ImageBlock(Id("img"), src, alt));
            _page.AddSection(sec);
            return this;
        }

        // Додаємо Footer
        public IPageBuilder AddFooter(string text)
        {
            var footer = new ContainerBlock(Id("footer"), "footer");
            footer.Add(new TextBlock(Id("footer_p"), text));
            _page.AddSection(footer);
            return this;
        }

        // Додає підготовлений блок користувача
        public IPageBuilder AddCustomBlock(IPageBlock block)
        {
            _page.AddSection(block);
            return this;
        }

        // Завершує збірку сторінки, повертає результат і очищає стан
        public Page Build()
        {
            var result = _page;
            _page = new Page(); //Скидання для наступної сторінки
            _seq = 0;
            return result;
        }
    }
}