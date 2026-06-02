using Lab_3.Adapter;
using Lab_3.Bridge;
using Lab_3.Composite;
using Lab_3.Composite.Observer;
using Lab_3.Composite.Strategy;
using Lab_3.Decorator;
using Lab_3.Flyweight;
using Lab_3.Proxy;

// Adapter
string logFile = "app.log";

Console.WriteLine("Консольний логер: ");
ILogger consoleLogger = new Logger();
consoleLogger.Log("Програма запущена");
consoleLogger.Warn("Низький заряд батареї");
consoleLogger.Error("З'єднання з базою даних перервано");

Console.WriteLine();
Console.WriteLine("Файловий логер: ");
ILogger fileLogger = new FileLoggerAdapter(logFile);
fileLogger.Log("Програма запущена");
fileLogger.Warn("Низький заряд батареї");
fileLogger.Error("З'єднання з базою даних перервано");

Console.WriteLine($"Лог збережено у файл: {logFile}");
Console.WriteLine();

Console.WriteLine("Вміст файлу app.log: ");
Console.WriteLine(File.ReadAllText(logFile));

// Decorator
static void PrintHero(IHero hero)
{
    Console.WriteLine("──────────────────────────────────────────");
    Console.WriteLine(hero.GetDescription());
    Console.WriteLine($"  ПІДСУМОК: Атака = {hero.Attack}, Захист = {hero.Defense}");
    Console.WriteLine();
}

// Воїн з кількома предметами одночасно
Console.WriteLine(">>> Воїн з повним екіпіруванням:");
IHero warrior = new Warrior();
warrior = new WeaponDecorator(warrior, "Двуручний меч", 10);
warrior = new ArmorDecorator(warrior, "Латні обладунки", 8);
warrior = new ArtifactDecorator(warrior, "Амулет Берсерка", 5, 3);
PrintHero(warrior);

// Маг з кількома предметами одночасно 
Console.WriteLine(">>> Маг з декількома артефактами:");
IHero mage = new Mage();
mage = new WeaponDecorator(mage, "Жезл Хаосу", 15);
mage = new ArmorDecorator(mage, "Мантія Тіней", 4);
mage = new ArtifactDecorator(mage, "Кристал Сили", 8, 2);
mage = new ArtifactDecorator(mage, "Кільце Всевладдя", 6, 1); // 2й артефакт!
PrintHero(mage);

// Паладін з мінімальним екіпіруванням
Console.WriteLine(">>> Паладін тільки зі щитом:");
IHero paladin = new Paladin();
paladin = new ArmorDecorator(paladin, "Священний щит", 20);
PrintHero(paladin);

// Один і той самий предмет на різних героях
Console.WriteLine(">>> Той самий артефакт «Перстень Долі» на різних героях:");

IHero w = new ArtifactDecorator(new Warrior(), "Перстень Долі", 3, 3);
IHero m = new ArtifactDecorator(new Mage(),    "Перстень Долі", 3, 3);
IHero p = new ArtifactDecorator(new Paladin(), "Перстень Долі", 3, 3);

PrintHero(w);
PrintHero(m);
PrintHero(p);

// Bridge 

static void PrintShape(Shape shape)
{
    shape.Draw();
    Console.WriteLine($"  Area = {shape.Area():F2}\n");
}

IRenderer raster = new RasterRenderer();
IRenderer vector = new VectorRenderer();

Console.WriteLine("Растровий рендеринг: ");
PrintShape(new Circle(raster, 5));
PrintShape(new Square(raster, 4));
PrintShape(new Triangle(raster, 6, 3));

Console.WriteLine("Векторний рендеринг: ");
PrintShape(new Circle(vector, 5));
PrintShape(new Square(vector, 4));
PrintShape(new Triangle(vector, 6, 3));

Console.WriteLine("Зміна рендерера «на льоту»: ");
Shape[] shapes =
{
    new Circle(raster,   7),
    new Circle(vector,   7),
    new Square(raster,   3),
    new Triangle(vector, 8, 5),
};

foreach (var s in shapes)
    PrintShape(s);

// Proxy

static void PrintResult(char[][] data)
{
    if (data.Length == 0) return;

    Console.WriteLine("Вміст файлу: ");
    foreach (char[] line in data)
        Console.WriteLine(new string(line));
    Console.WriteLine("─────────────\n");
}

File.WriteAllLines("public.txt", new[]
{
    "Hello, world!",
    "This is a public file.",
    "Anyone can read it."
});

File.WriteAllLines("secret_config.txt", new[]
{
    "DB_PASSWORD=supersecret",
    "API_KEY=12345"
});

File.WriteAllLines("notes.txt", new[]
{
    "Today was a good day.",
    "Finished lab work on patterns."
});

var baseReader = new SmartTextReader();

// Proxy #1: SmartTextChecker (logging) - логування
ISmartTextReader checkerReader = new SmartTextChecker(baseReader);

char[][] result1 = checkerReader.Read("public.txt");
PrintResult(result1);

char[][] result2 = checkerReader.Read("notes.txt");
PrintResult(result2);

// Proxy #2: SmartTextReaderLocker - блокування

// Блокуємо файли, що містять "secret" або "config" у назві
ISmartTextReader lockedReader =
    new SmartTextReaderLocker(baseReader, @"secret|config");

Console.WriteLine(">> Читаємо public.txt (дозволено):");
char[][] result3 = lockedReader.Read("public.txt");
PrintResult(result3);

Console.WriteLine(">> Читаємо secret_config.txt (заблоковано):");
char[][] result4 = lockedReader.Read("secret_config.txt");
PrintResult(result4);

// Обидва проксі у ланцюжку 
// Locker → Checker → RealReader
ISmartTextReader chainedReader =
    new SmartTextReaderLocker(
        new SmartTextChecker(baseReader),
        @"secret|config"
    );

Console.WriteLine(">> public.txt через ланцюжок:");
char[][] result5 = chainedReader.Read("public.txt");
PrintResult(result5);

Console.WriteLine(">> secret_config.txt через ланцюжок:");
char[][] result6 = chainedReader.Read("secret_config.txt");
PrintResult(result6);

// Composite

// Хелпер: рядок таблиці <tr><td>…</td>…</tr>
static LightElementNode MakeTr(params string[] cells) =>
    cells.Aggregate(
        new LightElementNode("tr"),
        (tr, text) => tr.Add(
            new LightElementNode("td", DisplayType.Inline)
                .Add(new LightTextNode(text))
        )
    );

// Хелпер: заголовковий рядок <tr><th>…</th>…</tr>
static LightElementNode MakeHeaderTr(params string[] headers) =>
    headers.Aggregate(
        new LightElementNode("tr"),
        (tr, text) => tr.Add(
            new LightElementNode("th", DisplayType.Inline)
                .Add(new LightTextNode(text))
        )
    );

var table = new LightElementNode("table", cssClasses: new[] { "students", "bordered" })
    .Add(new LightElementNode("caption")
        .Add(new LightTextNode("Student List")))
    .Add(new LightElementNode("thead")
        .Add(MakeHeaderTr("#", "Name", "Subject", "Grade")))
    .Add(new LightElementNode("tbody")
        .Add(MakeTr("1", "Alice",   "Math",    "A"))
        .Add(MakeTr("2", "Bob",     "Physics", "B+"))
        .Add(MakeTr("3", "Charlie", "CS",      "A+")));


Console.WriteLine(table.OuterHTML());

// Observer
Console.WriteLine("LightHTML — Патерн Спостерігач");

var button = new LightElementNode("button", DisplayType.Inline,
    cssClasses: new[] { "btn", "btn-primary" });
button.Add(new LightTextNode("Натисни мене"));

var div = new LightElementNode("div", cssClasses: new[] { "container" });
div.Add(button);

var logger  = new LogListener();
var click1  = new ClickListener("handler1");
var click2  = new ClickListener("handler2");
var hover   = new MouseOverListener("hoverHandler");
    
// Підписка на події 
Console.WriteLine("── Підписка ─────────────────────────────────");
button.AddEventListener("click", click1);
button.AddEventListener("click", click2);   
button.AddEventListener("mouseover", hover);
button.AddEventListener("click", logger);
button.AddEventListener("focus", logger);

div.AddEventListener("click", logger);

// Симулюємо події 
Console.WriteLine("\n Симуляція подій");
button.DispatchEvent("click");      
button.DispatchEvent("mouseover");  
button.DispatchEvent("focus");       
button.DispatchEvent("keydown");   

div.DispatchEvent("click");   

// Відписка і повторний dispatch 
Console.WriteLine("\n Відписка click2 і повторний click");
button.RemoveEventListener("click", click2);
button.DispatchEvent("click"); 

Console.WriteLine("\n outerHTML");
Console.WriteLine(div.OuterHTML());

// Статистика вузла 

Console.WriteLine($"<table> дочірніх вузлів : {table.ChildCount}");
Console.WriteLine($"<table> CSS класи : {string.Join(", ", table.CssClasses)}");
Console.WriteLine($"<table> тип відображення: {table.Display}");
Console.WriteLine($"<table> тип закриття : {table.Closing}");

var img = new LightElementNode("img",
    DisplayType.Inline, ClosingType.Single,
    cssClasses: new[] { "avatar" });
Console.WriteLine(img.OuterHTML());

var br = new LightElementNode("br",
    DisplayType.Inline, ClosingType.Single);
Console.WriteLine(br.OuterHTML());

var p1 = new LightElementNode("p", DisplayType.Block, cssClasses: new[] { "intro" })
    .Add(new LightTextNode("This course covers "))
    .Add(new LightElementNode("strong", DisplayType.Inline)
        .Add(new LightTextNode("design patterns")))
    .Add(new LightTextNode(" and "))
    .Add(new LightElementNode("em", DisplayType.Inline)
        .Add(new LightTextNode("software construction.")));
Console.WriteLine(p1.OuterHTML());

Console.WriteLine("\n── innerHTML параграфу ──");
Console.WriteLine(p1.InnerHTML(indent: 1));     

// Flyweight

// Генеруємо текст книги
// Генератор тексту книги 
static string[] GenerateBookLines(int count)
{
    var lines = new List<string>();
    var titles = new[] { "Chapter I", "Part II", "Book III", "Act IV" };
    var lorem = "Lorem ipsum dolor sit amet consectetur adipiscing elit " +
                "sed do eiusmod tempor incididunt ut labore et dolore magna aliqua";
    var words = lorem.Split(' ');
    var rng = new Random(42);

    lines.Add("The Great Novel"); // перший рядок → <h1>

    for (int i = 1; i < count; i++)
    {
        int roll = rng.Next(100);

        if (roll < 10)
        {
            // коротший за 20 символів → <h2>
            lines.Add(titles[rng.Next(titles.Length)]);
        }
        else if (roll < 25)
        {
            // починається з пробілу → <blockquote>
            int len = rng.Next(4, 10);
            lines.Add("  " + string.Join(" ", words.Skip(rng.Next(20)).Take(len)));
        }
        else
        {
            // звичайний параграф → <p>
            int len = rng.Next(8, 16);
            lines.Add(string.Join(" ", words.Skip(rng.Next(10)).Take(len)));
        }
    }

    return lines.ToArray();
}

string[] bookLines = GenerateBookLines(500);

// Підхід 1: без Легковаговика 
var naiveNodes = NaiveHtmlBuilder.Build(bookLines);

long naiveBytes = MemoryEstimator.EstimateNaiveBytes(naiveNodes);

Console.WriteLine("БЕЗ Легковаговика: ");

Console.WriteLine($"Вузлів створено       : {naiveNodes.Count}");
Console.WriteLine($"Об'єктів у пам'яті    : {naiveNodes.Count * 2} " +
                  "(LightElementNode + LightTextNode на кожен рядок)");
Console.WriteLine($"Приблизний розмір     : {naiveBytes:N0} байт " +
                  $"({naiveBytes / 1024.0:F1} KB)");

// Підхід 2: з Легковаговиком
var flyweightNodes = FlyweightHtmlBuilder.Build(bookLines);

long fwBytes = MemoryEstimator.EstimateFlyweightBytes(
    flyweightNodes, FlyweightFactory.CachedCount);

Console.WriteLine("З Легковаговиком");
Console.WriteLine($"Вузлів створено       : {flyweightNodes.Count}");
Console.WriteLine($"Унікальних flyweight  : {FlyweightFactory.CachedCount} " +
                  "(спільні для всіх вузлів однакового типу)");
Console.WriteLine($"Приблизний розмір     : {fwBytes:N0} байт " +
                  $"({fwBytes / 1024.0:F1} KB)");

FlyweightFactory.PrintStats();

// Порівняння 
Console.WriteLine("Порівняння");

double saved = (1.0 - (double)fwBytes / naiveBytes) * 100;
Console.WriteLine($"Економія пам'яті      : ~{saved:F1}%");
Console.WriteLine($"Naive  : {naiveBytes,10:N0} байт");
Console.WriteLine($"Flyweight: {fwBytes,8:N0} байт");

// ── Вивід перших 10 рядків HTML ──────────────────────────
Console.WriteLine("Перші 10 рядків HTML (Flyweight)");
foreach (var node in flyweightNodes.Take(10))
    Console.WriteLine(node.OuterHTML());
            
            
// Strategy

Console.WriteLine("LightHTML - Стратегія (Image)");

File.WriteAllBytes("test.png", new byte[] { 0x89, 0x50, 0x4E, 0x47 }); 

// Автоматичний вибір стратегії по href
Console.WriteLine("Автоматичний вибір стратегії ");

var localImage = new LightImageNode("test.png", "Локальне зображення");
var networkImage = new LightImageNode(
    "https://www.gstatic.com/webp/gallery/1.jpg", "Мережеве зображення");

Console.WriteLine($"\n Стратегія для '{localImage.Href}':");
byte[] localData = localImage.LoadImage();
Console.WriteLine($" Розмір: {localData.Length} байт");

Console.WriteLine($"\n Стратегія для '{networkImage.Href}':");
byte[] networkData = networkImage.LoadImage();
Console.WriteLine($" Розмір: {networkData.Length} байт");

Console.WriteLine("\n Повторне завантаження (кеш) ");
localImage.LoadImage();

Console.WriteLine("\nHTML дерево з Image елементами ");

var article = new LightElementNode("article")
    .Add(new LightElementNode("h1")
        .Add(new LightTextNode("Галерея зображень")))
    .Add(localImage)
    .Add(networkImage)
    .Add(new LightElementNode("p")
        .Add(new LightTextNode("Кінець галереї.")));

Console.WriteLine(article.OuterHTML());

Console.WriteLine("Явна передача стратегії");
var customImage = new LightImageNode(
    "some/path/image.jpg",
    "Кастомна стратегія",
    new FileImageLoadStrategy());   
customImage.LoadImage();
            