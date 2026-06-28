using Lab_3.Composite;
using Lab_3.Composite.Iterator;

static string Describe(LightNode node) =>
    node is LightElementNode el
        ? $"<{el.TagName}>"
        : $"\"{((LightTextNode)node).Text}\"";

var b = new LightElementNode("b", DisplayType.Inline)
    .Add(new LightTextNode("bold"));

var p = new LightElementNode("p")
    .Add(b)
    .Add(new LightTextNode("x"));

var h1 = new LightElementNode("h1")
    .Add(new LightTextNode("Hi"));

var footer = new LightElementNode("footer")
    .Add(new LightTextNode("©2026"));

var div = new LightElementNode("div", cssClasses: new[] { "root" })
    .Add(h1)
    .Add(p)
    .Add(footer);

Console.WriteLine("Iterator — обхід дерева LightHTML");

// Обхід у глибину (DFS)
Console.WriteLine("Depth-First Search (в глибину)");
var dfsTree = new HtmlTree(div, TraversalMode.DepthFirst);
foreach (var node in dfsTree)
    Console.WriteLine($"  {Describe(node)}");
    
// Обхід у ширину (BFS)
Console.WriteLine("\nBreadth-First Search (в ширину)");
var bfsTree = new HtmlTree(div, TraversalMode.BreadthFirst);
foreach (var node in bfsTree)
    Console.WriteLine($"  {Describe(node)}");

// Підрахунок вузлів 
Console.WriteLine("\nПрактичне застосування ");
int elementCount = dfsTree.Count(n => n is LightElementNode);
int textCount     = dfsTree.Count(n => n is LightTextNode);
Console.WriteLine($"Всього елементів: {elementCount}");
Console.WriteLine($"Всього текстових вузлів: {textCount}");

// Пошук першого елемента з певним тегом через ітератор
var found = dfsTree.OfType<LightElementNode>()
    .FirstOrDefault(el => el.TagName == "footer");
Console.WriteLine($"  Знайдено <footer>?  : {found != null}");