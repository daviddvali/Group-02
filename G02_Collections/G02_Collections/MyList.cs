using System.Collections;

namespace G02_Collections;

class MyList : BaseCollection, IList
{
    public int Add(object? value)
    {
        if (Count == _items.Length)
        {
            int capacity;
            if (_items.Length == 0)
            {
                capacity = 5;
            }
            else
            {
                capacity = _items.Length * 2;
            }
            ArrayResize(ref _items, capacity);
        }
        _items[Count] = value;
        Count++;
        return Count - 1;
    }

    public void Insert(int index, object? value)
    {
        if (index < 0 || index > Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        if (Count == _items.Length)
        {
            int capacity;
            if (_items.Length == 0)
            {
                capacity = 4;
            }
            else
            {
                capacity = _items.Length * 2;
            }
            ArrayResize(ref _items, capacity);

        }
        for (int i = Count; i > index; i--)
        {
            _items[i] = _items[i - 1];
        }
        _items[index] = value;
        Count++;

    }

    public void Remove(object? value)
    {
        for (int i = 0; i < Count; i++)
        {
            if (_items[i] == value)
            {
                RemoveAt(i);
                return;
            }
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
        for (int i = index; i < Count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }
        Count--;
        _items[Count] = null;
    }

    public void Clear()
    {
        for (int i = 0; i < Count; i++)
        {
            _items[i] = null;
        }
        Count = 0;
    }

    //todo: We need this method in the stack and queue as well.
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

    public object? this[int index]
    {
        get
        {
            ValidateIndex(index);
            return _items[index];
        }
        set
        {
            ValidateIndex(index);
            _items[index] = value;
        }
    }

    public bool IsFixedSize => false;
    public bool IsReadOnly => false;

    private void ValidateIndex(int index)
    {
        if (index < 0 || index >= Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index));
        }
    }
}
