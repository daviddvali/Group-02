using System.Collections;

namespace Fauna;

class Program
{
    static void Main()
    {
        MyStack stack = new MyStack();

        stack.Push("Sandro");
        stack.Push("Demetre");
        stack.Push("Shalva");
        stack.Push("Nana");

        while (stack.Count > 0)
        {
            Console.WriteLine(stack.Pop());
        }
    }
}