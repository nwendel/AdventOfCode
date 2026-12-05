namespace AdventOfCode.Common;

public class BreadthFirstSearch<T>
    where T : notnull
{
    private readonly T _start;
    private readonly Queue<T> _queue = new();
    private readonly Dictionary<T, long> _distances = [];
    private readonly Dictionary<T, T> _previous = [];
    private T _current;

    public BreadthFirstSearch(T start)
    {
        _start = start;
        _current = start;
        _distances[start] = 0;
        _queue.Enqueue(start);
    }

    public IEnumerable<T> Visited => _distances.Keys;

    public bool TryNext([MaybeNullWhen(false)] out T node)
    {
        if (_queue.Count == 0)
        {
            node = default;
            return false;
        }

        node = _queue.Dequeue();
        _current = node;
        return true;
    }

    public void TryAdd(T node)
    {
        if (_distances.ContainsKey(node))
        {
            return;
        }

        _distances[node] = _distances[_current] + 1;
        _previous[node] = _current;
        _queue.Enqueue(node);
    }

    public void TryAdd<TItem>(IEnumerable<TItem> items, Func<TItem, T> toNode)
    {
        foreach (var item in items)
        {
            TryAdd(toNode(item));
        }
    }

    public bool Contains(T node)
        => _distances.ContainsKey(node);

    public long DistanceTo(T node)
        => _distances[node];

    public T[] PathTo(T node)
    {
        var path = new List<T> { node };

        while (!EqualityComparer<T>.Default.Equals(node, _start))
        {
            node = _previous[node];
            path.Add(node);
        }

        path.Reverse();
        return path.ToArray();
    }
}
