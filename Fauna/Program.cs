using System.Collections;
using System.Diagnostics;
using System.Reflection;

namespace Fauna;

class Program
{
    static void Main()
    {
        const int count = 1000000;
        Stopwatch stopwatch = new Stopwatch();
        long result1 = 0, result2 = 0;

        Console.Clear();
        Console.WriteLine($"Starting Stack testing for {count} iterations");
        stopwatch.Start();
        Stack stack = new Stack();
        for (int i = 0; i < count; i++)
        {
            stack.Push(i);
        }
        //StackInspector.Print(stack, count);
        while (stack.Count > 0)
        {
            result1 += (int)stack.Pop();
        }
        stopwatch.Stop();
        Console.WriteLine($"Stack testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result1: {result1}");
        stopwatch.Reset();





        //=============================
        //=============================

        stopwatch.Start();
        MyStack myStack = new MyStack();
        for (int i = 0; i < count; i++)
        {
            myStack.Push(i);
        }
        Debug.WriteLine($" there is {count} counts when pushing");

        //StackInspector.Print(myStack, count);


        while (myStack.Count > 0)
        {
            result2 += (int)myStack.Pop();
        }
        stopwatch.Stop();
        Console.WriteLine($"MyStack testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result2: {result2}");

        Console.WriteLine();
        if (result1 == result2)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Results are equal.");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Results are not equal.");
        }
        Console.ResetColor();

        //const int count = 100000;
        //Stopwatch stopwatch = new Stopwatch();
        //long result1 = 0, result2 = 0;

        //Console.Clear();
        //Console.WriteLine($"Starting Stack testing for {count} iterations");
        //stopwatch.Start();
        //Queue queue = new Queue();
        //for (int i = 0; i < count; i++)
        //{
        //    queue.Enqueue(i);
        //}
        //Debug.WriteLine($" there is {count} counts when pushing");

        //while (queue.Count > 0)
        //{
        //    result1 += (int)queue.Dequeue();
        //}
        //stopwatch.Stop();
        //Console.WriteLine($"Queue testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        //Console.WriteLine($"Result1: {result1}");
        //stopwatch.Reset();

        //Console.WriteLine($"\nStarting MyStack testing for {count} iterations");





        //stopwatch.Start();
        //MyQueue myQueue = new MyQueue();
        //for (int i = 0; i < count; i++)
        //{
        //    myQueue.Enqueue(i);
        //}
        //Debug.WriteLine($" there is {count} counts when pushing");

        //while (myQueue.Count > 0)
        //{
        //    result2 += (int)myQueue.Dequeue();
        //}
        //stopwatch.Stop();
        //Console.WriteLine($"MyQueue testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        //Console.WriteLine($"Result2: {result2}");

        //Console.WriteLine();
        //if (result1 == result2)
        //{
        //    Console.ForegroundColor = ConsoleColor.Green;
        //    Console.WriteLine("Results are equal.");
        //}
        //else
        //{
        //    Console.ForegroundColor = ConsoleColor.Red;
        //    Console.WriteLine("Results are not equal.");
        //}
        //Console.ResetColor();
    }
}

