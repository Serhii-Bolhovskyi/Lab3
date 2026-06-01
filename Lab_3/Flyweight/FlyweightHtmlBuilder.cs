using Lab_3.Composite;

namespace Lab_3.Flyweight;

public static class FlyweightHtmlBuilder
{
    // Заздалегідь отримуємо / реєструємо всі 4 типи тегів
    private static readonly ElementTypeFlyweight Fw_H1 =
        FlyweightFactory.Get("h1", DisplayType.Block, ClosingType.WithClosingTag);
    private static readonly ElementTypeFlyweight Fw_H2 =
        FlyweightFactory.Get("h2", DisplayType.Block, ClosingType.WithClosingTag);
    private static readonly ElementTypeFlyweight Fw_Blockquote =
        FlyweightFactory.Get("blockquote", DisplayType.Block, ClosingType.WithClosingTag);
    private static readonly ElementTypeFlyweight Fw_P =
        FlyweightFactory.Get("p", DisplayType.Block, ClosingType.WithClosingTag);

    public static List<LightNode> Build(string[] lines)
    {
        var nodes = new List<LightNode>();
        bool firstLine = true;

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line)) continue;

            ElementTypeFlyweight fw;

            if (firstLine)
            {
                fw = Fw_H1;
                firstLine = false;
            }
            else if (line.Length < 20)
            {
                fw = Fw_H2;
            }
            else if (line[0] == ' ' || line[0] == '\t')
            {
                fw = Fw_Blockquote;
            }
            else
            {
                fw = Fw_P;
            }

            nodes.Add(new FlyweightHtmlNode(fw, line.Trim()));
        }

        return nodes;
    }
}