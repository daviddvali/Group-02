using System;
using System.Collections.Generic;
using System.Text;

namespace Fauna;

class MyQueue
{
    Object[] objects = new Object[0];

    public int Count
    {
        get
        {
            return objects.Length;
        }
    }


    public void Enqueue(object item)
    {
        Array.Resize(ref objects, objects.Length + 1);

        objects[objects.Length - 1] = item;
        Console.WriteLine("Pushed: " + item);
    }

    public object DequeueFirst()
    {

        var firstIndex = objects[objects.Length - objects.Length];

        for (int i = 0; i < objects.Length - 1; i++)
        {
            objects[i] = objects[i + 1];
        }

        Array.Resize(ref objects, objects.Length - 1);

        return firstIndex;
    }
    public object DequeueSecond()
    {
        var firstIndex = objects[objects.Length - objects.Length];

        Console.WriteLine($"Dequeued: {firstIndex}");

        Array.Reverse(objects);
        
        Array.Resize(ref objects, objects.Length - 1);

        Array.Reverse(objects);

        return firstIndex;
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
}
