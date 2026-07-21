using Lab_3.Composite;

Console.WriteLine("State — життєвий цикл елемента в DOM");

var div = new LightElementNode("div", cssClasses: new[] { "card" })
    .Add(new LightTextNode("Контент картки"));

Console.WriteLine($"Початковий стан: {div.State.Name} \n");

//  Спроби дій у стані Created 
Console.WriteLine("У стані Created:  ");
div.Remove();         
div.ApplyClass("dark"); 

//  Вставка у DOM 
Console.WriteLine("\n Insert():  ");
div.Insert();
Console.WriteLine($"Поточний стан: {div.State.Name}");
//  Повторна вставка — ігнорується 
Console.WriteLine("\n Повторний Insert(): ");
div.Insert();

//  Дії у стані Inserted 
Console.WriteLine("\n У стані Inserted ");
div.ApplyClass("highlighted"); // тепер "live" зміна
Console.WriteLine(div.OuterHTML());

//  Видалення 
Console.WriteLine("\n Remove() ");
div.Remove();
Console.WriteLine($"  Поточний стан: {div.State.Name}");

//  Дії у термінальному стані Removed 
Console.WriteLine("\n У стані Removed ");
div.Insert();
div.Remove();
div.ApplyClass("anything");