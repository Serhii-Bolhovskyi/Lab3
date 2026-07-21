using Lab_3.Composite;
using Lab_3.Composite.Visitor;


Console.WriteLine("Visitor — операції над деревом LightHTML");

// Будуємо тестове дерево
var img = new LightElementNode("img", DisplayType.Inline, ClosingType.Single);


var article = new LightElementNode("article", cssClasses: new[] { "post" })
    .Add(new LightElementNode("h1", cssClasses: new[] { "title" })
        .Add(new LightTextNode("Заголовок статті")))
    .Add(new LightElementNode("p", cssClasses: new[] { "intro", "post" })
        .Add(new LightTextNode("Перший абзац тексту.")))
    .Add(img)
    .Add(new LightElementNode("p")
        .Add(new LightTextNode("")));   // порожній текст —  валідація


// Visitor 1: статистика 
Console.WriteLine(" StatsVisitor ");
var stats = new StatsVisitor();
article.Accept(stats);
stats.PrintReport();        

//  Visitor 2: збір CSS-класів 
Console.WriteLine("\n CssClassCollectorVisitor ");
var collector = new CssClassCollectorVisitor();
article.Accept(collector);
Console.WriteLine($"  Унікальні класи: {string.Join(", ", collector.Classes)}");

//  Visitor 3: валідація 
Console.WriteLine("\n ValidationVisitor ");
var validator = new ValidationVisitor();
article.Accept(validator);

if (validator.Issues.Count == 0)
    Console.WriteLine("  Проблем не знайдено.");
else
    foreach (var issue in validator.Issues)
        Console.WriteLine($"  ⚠ {issue}");

//  Visitor 4: pretty-print дерева 
Console.WriteLine("\n PrintTreeVisitor ");
var printer = new PrintTreeVisitor();
article.Accept(printer);
