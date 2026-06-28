using Lab_3.Composite;

Console.WriteLine("Template Method — Lifecycle hooks");

Console.WriteLine("Створення звичайного елемента <div>");
var div = new LightElementNode("div", cssClasses: new[] { "card", "shadow" });
div.Add(new LightTextNode("Hello World!"));

Console.WriteLine("\n Вставка у DOM (Insert): ");
div.Insert();

Console.WriteLine("\nПовторна вставка: ");
div.Insert();

Console.WriteLine("\nВидалення з DOM (Remove): ");
div.Remove();

Console.WriteLine("\nСпроба видалити в 2ге: ");
div.Remove();

// Кастомний елемент з перевизначеними хуками
Console.WriteLine("\n\nСтворення кастомного <img> з хуками: ");
var image = new LoggingImageNode("cat.png", "Кіт на дивані");

Console.WriteLine("\n Вставка кастомного елемента: ");
image.Insert();

Console.WriteLine("\n outerHTML результат: ");
Console.WriteLine(image.OuterHTML());