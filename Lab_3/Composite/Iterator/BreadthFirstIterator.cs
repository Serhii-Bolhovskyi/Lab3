namespace Lab_3.Composite.Iterator;

public class BreadthFirstIterator : IHtmlIterator
{
    private readonly Queue<LightNode> _queue = new();
    private LightNode? _current;

    public BreadthFirstIterator(LightNode root)
    {
        _queue.Enqueue(root);
    }

    public LightNode Current => _current
                                ?? throw new InvalidOperationException("Iterator не вказує на елемент.");

    object System.Collections.IEnumerator.Current => Current;

    public bool MoveNext()
    {
        if (_queue.Count == 0) return false;

        _current = _queue.Dequeue();

        foreach (var child in _current.Children)
            _queue.Enqueue(child);

        return true;
    }

    public void Reset() => throw new NotSupportedException();
    public void Dispose() { }
}