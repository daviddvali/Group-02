namespace G02_Collections;

class MyQueue : BaseCollection
{
    public void Enqueue(object? item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, _items.Length * 2);
        }

        _items[Count] = item;
        Count++;
    }

    //todo: Should be optimized to avoid shifting elements on every dequeue operation.
    //We can use a circular buffer approach or maintain a head index to avoid shifting elements.
    public object? Dequeue()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }
        object? item = _items[0];
        for (int i = 0; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }
        Count--;
        _items[Count] = null;
        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
        {
            throw new InvalidOperationException();
        }
        return _items[0];
    }
}
