namespace Lab_3.Composite.Iterator;

public class HtmlTree : IEnumerable<LightNode>
{
    private readonly LightNode _root;
    private readonly TraversalMode _mode;

    public HtmlTree(LightNode root, TraversalMode mode = TraversalMode.DepthFirst)
    {
        _root = root;
        _mode = mode;
    }

    public IEnumerator<LightNode> GetEnumerator() =>
        _mode == TraversalMode.DepthFirst
            ? new DepthFirstIterator(_root)
            : new BreadthFirstIterator(_root);

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() =>
        GetEnumerator();
}