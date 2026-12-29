namespace G02_Collections;

class MyQueue : BaseCollection
{
    private int _head = 0;
    private int _tail = 0;

    public void Enqueue(object? item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, _items.Length * 2);
        }

        _items[_tail] = item;

        _tail = (_tail + 1) % _items.Length;

        Count++;
    }

    public object? Dequeue()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }

        object? item = _items[_head];

        _items[_head] = null;

        _head = (_head + 1) % _items.Length;

        Count--;

        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }

        return _items[_head];
    }

    public bool Contains(object? value)
    {
        return IndexOf(value) >= 0;
    }

    public int IndexOf(object? value)
    {
        return IndexOf(value, 0);
    }

    public int IndexOf(object? value, int startIndex)
    {
        ValidateIndex(startIndex);

        for (int i = startIndex; i < Count; i++)
        {
            int actualIndex = (_head + i) % _items.Length;

            if (Equals(_items[actualIndex], value))
            {
                return i;
            }
        }

        return -1;
    }

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}