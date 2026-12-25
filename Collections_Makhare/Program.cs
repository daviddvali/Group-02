using List_Stack_Queue;
using System.Collections;

namespace G02_Collections
{
    internal class Program
        {
            static void Main(string[] args)
            {
                MyList list = new MyList();
                list.Add("Anano");
                list.Add("Anuka");
                list.Add("Kristi");
                list.Insert(1, "Mariami");
                list.Add("Adolph");
                list.Add("David");
                list.Add("Luka");


                for (int i = 0; i < list.Count; i++)
                {
                    Console.WriteLine($"{i}: {list[i]}");
                }
                MyStack stack = new MyStack();
                stack.Push("Sandro");
                stack.Push("Demetre");
                stack.Push("Shalva");
                stack.Push("Nana");
                while (stack.Count > 0)
                {
                    Console.WriteLine(stack.Pop());
                }
                MyQueue queue = new MyQueue();
                queue.Enqueue("Giorgi");
                queue.Enqueue("Zviadi");
                queue.Enqueue("Nukri");
                queue.Enqueue("Gaiozi");
                while (queue.Count > 0)
                {
                    Console.WriteLine(queue.Dequeue());
                }
            }
        }
    }
