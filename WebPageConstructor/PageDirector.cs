namespace WebPageConstructor
{
    // Клас який знає, в якому порядку збирати типові шаблони сторінок
    public class PageDirector
    {
        private readonly IPageBuilder _b;

        // Конструктор приймає конкретного будівельника
        public PageDirector(IPageBuilder builder) => _b = builder;

        //Landing Page для магазину електроніки
        public Page BuildLandingPage()
        {
            return _b
                .SetTitle("NeoGadgets | DIY Electronics")
                .SetTheme("cyber-dark")
                .AddHeader("NeoGadgets", "Створи своє майбутнє власноруч")
                .AddNavigation("Каталог", "Мікроконтролери", "Дисплеї", "Інструкції")
                .AddHeroSection(
                    "Кишенькова магія на Wemos D1",
                    "Створюй портативні анімації, розумні пристрої та IoT-гаджети з нашими преміальними наборами для пайки та програмування.",
                    "Замовити набір")
                .AddContentSection(
                    "Чому ми?",
                    "Тільки якісні компоненти, OLED-дисплеї без битих пікселів та детальні гайди для легкого старту.")
                .AddImageSection("setup.jpg", "Набір для збірки портативного дисплея")
                .AddFooter("© 2026 NeoGadgets")
                .Build();
        }

        //портфоліо Software-інженера
        public Page BuildPortfolioPage()
        {
            return _b
                .SetTitle("Software Engineer Portfolio")
                .SetTheme("minimalist-light")
                .AddHeader("Інженерія та Алгоритми", "Чистий код, надійна архітектура")
                .AddNavigation("Проєкти", "GitHub", "Стек", "Контакти")
                .AddContentSection(
                    "Спеціалізація (Спец. 121)",
                    "Розробляю кросплатформні рішення на C#, Java, C++ та Python. Проєктую реляційні бази даних та десктопні застосунки (Windows Forms).")
                .AddImageSection("csharp.jpg", "Схема бази даних новинного порталу")
                .AddImageSection("oop.png", "Фрагмент архітектури ООП")
                .AddContentSection(
                    "Досвід та навички",
                    "Від розробки складних CRM-систем до написання алгоритмів та лабораторних з об'єктно-орієнтованого програмування.")
                .AddFooter("Шукаєте надійний бекенд? Зв'яжіться зі мною на GitHub.")
                .Build();
        }

        //Блог про веб-дизайн та ігрові інтерфейси
        public Page BuildBlogPage()
        {
            return _b
                .SetTitle("Neon & UI | Design Blog")
                .SetTheme("premium-dark")
                .AddHeader("Естетика Інтерфейсів", "Неон, мінімалізм та геймдизайн")
                .AddNavigation("Статті", "UI-Кіти", "Натхнення", "RSS")
                .AddHeroSection(
                    "Колір та настрій: як ігри надихають веб-дизайн",
                    "Розбираємо, як використовувати атмосферу та палітри улюблених персонажів (наприклад, Коломбіни з Genshin Impact) для створення преміальних темних тем у Figma.",
                    "Читати статтю")
                .AddContentSection(
                    "Останні тренди",
                    "Чому темні фони, фіолетові неон-акценти та м'які градієнти роблять ваш проєкт візуально дорожчим.")
                .AddFooter("Залишайся на темному боці дизайну. Нові статті щотижня.")
                .Build();
        }
    }
}