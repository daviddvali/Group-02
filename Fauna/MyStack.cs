using System.Diagnostics;
using System.Drawing;

namespace Fauna;

class MyStack
{
    //private object[] _items = new object[0];

    private object?[] _array; // Storage for stack elements. Do not rename (binary serialization)
    private int _size; // Number of items in the stack. Do not rename (binary serialization)
    private int _version; // Used to keep enumerator in sync w/ collection. Do not rename (binary serialization)

   private const int _defaultCapacity = 10;


    public MyStack()
    {
        _array = new object[_defaultCapacity];
        _size = 0;
        _version = 0;
    }

    public int Count
    {
        get
        {
            return _size;
        }
    }

    public void Push(object obj)
    {
        if (_size == _array.Length)
        {
            object[] newArray = new object[2 * _array.Length];
            Array.Copy(_array, newArray, _size);
            _array = newArray;
        }
        _array[_size++] = obj;
        _version++;
    }


    public object Pop()
    {
        if (_size == 0)
            throw new InvalidOperationException();

        _version++;
        object? obj = _array[--_size];
        _array[_size] = null;     // Free memory quicker.
        return obj;
    }

    public void PrintObject()
    {
        Debug.WriteLine($"daprint e: {string.Join(", ", _array)}");

    }

    public object Peek()
    {
        if(_size == 0)
        {
            throw new InvalidOperationException("Stack is empty.");
        }

        return _array[_size - 1];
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
