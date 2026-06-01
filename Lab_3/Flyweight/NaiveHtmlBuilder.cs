using Lab_3.Composite;

namespace Lab_3.Flyweight;

public static class NaiveHtmlBuilder
{
    public static List<LightNode> Build(string[] lines)
    {
        var nodes = new List<LightNode>();
        bool firstLine = true;

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            LightElementNode element;

            if (firstLine)
            {
                // Правило a: перший рядок — <h1>
                element = new LightElementNode("h1");
                firstLine = false;
            }
            else if (line.Length < 20)
            {
                // Правило b: менше 20 символів — <h2>
                element = new LightElementNode("h2");
            }
            else if (line[0] == ' ' || line[0] == '\t')
            {
                // Правило c: починається з пробілу — <blockquote>
                element = new LightElementNode("blockquote");
            }
            else
            {
                // Правило d: все інше — <p>
                element = new LightElementNode("p");
            }

            element.Add(new LightTextNode(line.Trim()));
            nodes.Add(element);
        }

        return nodes;
    }
}