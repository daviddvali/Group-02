namespace G02_Collections;

class MyStack : BaseCollection
{
    public void Push(object? item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, _items.Length * 2);
        }

        _items[Count] = item;
        Count++;
    }

    public object? Pop()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }

        object? item = _items[Count - 1];

        _items[Count - 1] = null;
        Count--;

        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }

        return _items[Count - 1];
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
            if (Equals(_items[i], value))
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