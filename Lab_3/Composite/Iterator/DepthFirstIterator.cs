namespace Lab_3.Composite.Iterator;

public class DepthFirstIterator : IHtmlIterator
{
    private readonly Stack<LightNode> _stack = new();
    private LightNode? _current;

    public DepthFirstIterator(LightNode root)
    {
        _stack.Push(root);
    }

    public LightNode Current => _current 
                                ?? throw new InvalidOperationException("Iterator не вказує на елемент.");

    object System.Collections.IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (_stack.Count == 0) return false;

        _current = _stack.Pop();
        
        for (int i = _current.Children.Count - 1; i >= 0; i--)
            _stack.Push(_current.Children[i]);

        return true;
    }

    public void Reset() => throw new NotSupportedException();
    public void Dispose() { }
}