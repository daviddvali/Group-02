namespace Fauna;

class MyStack
{
    private object[] _items = new object[0];

    public int Count
    {
        get
        {
            return _items.Length;
        }
    }

    public void Push(object item)
    {
        Array.Resize(ref _items, _items.Length + 1);
        _items[_items.Length - 1] = item;
    }

    public object Pop()
    {
        var item = Peek();
        Array.Resize(ref _items, _items.Length - 1);
        return item;
    }

    public object Peek()
    {
        if(_items.Length == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }
        return _items[_items.Length - 1];
    }

    public static void ArrayResize(ref object[] array, int newSize)
    {
        object[] temporary = new object[newSize];

        int limit = array.Length;
        if (newSize < limit)
        {
            limit = newSize;
        }

        for (int i = 0; i < limit; i++)
        {
            temporary[i] = array[i];
        }

        array = temporary;
    }
}
