using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
 
namespace Fauna;

class MyQueue
{
    Object[] objects = new Object[0];


    private object?[] _array; // Do not rename (binary serialization)
    private int _head; // First valid element in the queue. Do not rename (binary serialization)
    private int _tail; // Last valid element in the queue. Do not rename (binary serialization)
    private int _size; // Number of elements. Do not rename (binary serialization)
    private readonly int _growFactor; // 100 == 1.0, 130 == 1.3, 200 == 2.0. Do not rename (binary serialization)
    private int _version; // Do not rename (binary serialization)

    private const int MinimumGrow = 4;
    private const int capacity = 10;

    public MyQueue(int growFactor = 4)
    {
        _array = new object[capacity];
        _head = 0;
        _tail = 0;
        _size = 0;
        _growFactor = (int)(growFactor * 100);
    }

    public int Count
    {
        get
        {
            return _size;
        }
    }


    public void Enqueue(object obj)
    {
        if (_size == _array.Length)
        {
            int newcapacity = (int)((long)_array.Length * (long)_growFactor / 100);
            if (newcapacity < _array.Length + MinimumGrow)
            {
                newcapacity = _array.Length + MinimumGrow;
            }
            SetCapacity(newcapacity);
        }

        _array[_tail] = obj;
        _tail = (_tail + 1) % _array.Length;
        _size++;
        _version++;
    }

    public object Dequeue()
    {

        if (Count == 0)
            throw new InvalidOperationException();

        object? removed = _array[_head];
        _array[_head] = null;
        _head = (_head + 1) % _array.Length;
        _size--;
        _version++;
        return removed;
    }
   

    public object Peek()
    {
        try
        {
            return objects[objects.Length - objects.Length];
        }
        catch (IndexOutOfRangeException)
        {
            throw new InvalidOperationException("Queue is empty.");
        }
       
      
    }
    private void SetCapacity(int capacity)
    {
        object[] newarray = new object[capacity];
        if (_size > 0)
        {
            if (_head < _tail)
            {
                Array.Copy(_array, _head, newarray, 0, _size);
            }
            else
            {
                Array.Copy(_array, _head, newarray, 0, _array.Length - _head);
                Array.Copy(_array, 0, newarray, _array.Length - _head, _tail);
            }
        }

        _array = newarray;
        _head = 0;
        _tail = (_size == capacity) ? 0 : _size;
        _version++;
    }
}
