namespace G02_Collections;

class MyQueue : BaseCollection
{
    private int _first = 0;

    protected override object? GetItem(int index)
    {
        int position = (_first + index) % _items.Length;
        return _items[position];
    }

    public void Enqueue(object? item)
    {
        if (Count == _items.Length)
        {
            object?[] temporary = new object?[_items.Length * 2];
            for (int i = 0; i < Count; i++)
            {
                temporary[i] = GetItem(i);
            }
            _items = temporary;
            _first = 0;
        }

        int position = (_first + Count) % _items.Length;
        _items[position] = item;
        Count++;
    }

    public object? Dequeue()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }
        object? item = _items[_first];
        _items[_first] = null;
        _first++;
        if (_first == _items.Length)
        {
            _first = 0;
        }
        Count--;
        if (Count == 0)
        {
            _first = 0;
        }
        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }
        return _items[_first];
    }
}
