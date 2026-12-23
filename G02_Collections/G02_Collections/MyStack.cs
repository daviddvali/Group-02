namespace G02_Collections;

class MyStack : BaseCollection
{
    public void Push(object item)
    {
        if (Count == _items.Length)
        {
            ArrayResize(ref _items, _items.Length * 2);
        }

        _items[Count++] = item;
    }

    public object? Pop()
    {
        if (Count == 0)
            throw new InvalidOperationException();

        object? item = _items[--Count];
        _items[Count] = null;
        return item;
    }

    public object? Peek()
    {
        if (Count == 0)
            throw new InvalidOperationException();

        return _items[Count - 1];
    }

    public override void CopyTo(Array array, int index)
    {
        throw new NotImplementedException();
    }
}
