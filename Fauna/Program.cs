using System.Collections;

namespace Fauna;

class Program
{

    //    static void Main()
    //    {
    //        MyStack stack = new MyStack();

    //        Console.WriteLine(stack.Count);
    //        stack.Push("Sandro");
    //        stack.Push("Demetre");
    //        stack.Push("Shalva");
    //        stack.Push("Nana");

    //        //Console.WriteLine($"Popped: {stack.Pop()}");
    //        //Console.WriteLine($"Popped: {stack.Pop()}");
    //        //Console.WriteLine($"Peeked: {stack.Peek()}");
    //        //Console.WriteLine($"Popped: {stack.Pop()}");
    //        //Console.WriteLine($"Popped: {stack.Pop()}");

    //        while (stack.Count > 0)
    //        {
    //            Console.WriteLine(stack.Pop());
    //        }
    //    }
    //}


    static void Main()
    {
        MyQueue queue = new MyQueue();

        try
        {



            Console.WriteLine($"{queue.Count}");

            //Console.WriteLine($"Peeked: {queue.Peek()}");
            queue.Enqueue("Sandro");
            queue.Enqueue("Demetre");
            //Console.WriteLine(queue.Dequeue());
            queue.Enqueue("Shalva");
            queue.Enqueue("Nana");
 
             
             

            queue.Enqueue("Sandro");
            queue.Enqueue("Demetre");
            //Console.WriteLine(queue.Dequeue());
            queue.Enqueue("Shalva");
            queue.Enqueue("Nana");

  

 
        }
        catch (Exception e)
        {
            Console.WriteLine($"{e} es exception ia ");
        }

        Console.WriteLine($"pikia es {queue.Peek()}");
         

        while (queue.Count > 0)
        {
            Console.WriteLine(queue.DequeueFirst());
        }
    }
}
