using Lab_3.Composite;
using Lab_3.Composite.Command;

Console.WriteLine("Command — редагування з Undo/Redo");

var div = new LightElementNode("div", cssClasses: new[] { "container" });
var editor = new HtmlEditor();

Console.WriteLine(" Початковий стан: ");
Console.WriteLine(div.OuterHTML());

// Виконання серії команд
Console.WriteLine("\nВиконання команд: ");
editor.Execute(new AddChildCommand(div, new LightElementNode("h1")
    .Add(new LightTextNode("Заголовок: "))));
editor.Execute(new AddChildCommand(div, new LightElementNode("p")
    .Add(new LightTextNode("Параграф тексту."))));
editor.Execute(new AddClassCommand(div, "highlighted"));
editor.Execute(new AddClassCommand(div, "rounded"));

Console.WriteLine("\nСтан після команд: ");
Console.WriteLine(div.OuterHTML());
editor.PrintHistory();

//  Undo 2 рази поспіль 
Console.WriteLine("\nUndo × 2: ");
editor.Undo();
editor.Undo();

Console.WriteLine("\n Стан після Undo: ");
Console.WriteLine(div.OuterHTML());
editor.PrintHistory();

// Redo один раз
Console.WriteLine("\nRedo × 1");
editor.Redo();

Console.WriteLine("\n Стан після Redo");
Console.WriteLine(div.OuterHTML());
editor.PrintHistory();

//  Видалення дочірнього елемента з Undo 
Console.WriteLine("\n Видалення дочірнього елемента: ");
editor.Execute(new RemoveChildCommand(div, 0)); // видаляємо <h1>
Console.WriteLine(div.OuterHTML());

Console.WriteLine("\n Undo видалення: ");
editor.Undo();
Console.WriteLine(div.OuterHTML());