using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Fauna;

class MyStack
{
    Object[] objects = new Object[0];
    public int Count
    {
        get
        {
            return objects.Length;
        }
    }

    public void Push(object item)
    {

        Array.Resize(ref objects, objects.Length + 1);

        objects[objects.Length - 1] = item;
        Console.WriteLine("Pushed: " + item);
    }

    public object Pop()
    {
        var lastIndexValue = objects[objects.Length - 1];

        Array.Resize(ref objects, objects.Length - 1);

        return lastIndexValue;
    }


    public object Peek()
    {
        {
            return objects[objects.Length - 1];

        }
    }
}

