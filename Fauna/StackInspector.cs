using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;

namespace Fauna;

public static class StackInspector
{
    public static void Print(Object obj, int count)
    {
        if (obj is Stack stack)
        {

            FieldInfo field = typeof(Stack).GetField(
                "_array",
                BindingFlags.Instance | BindingFlags.NonPublic);

            object[] internalArray = field?.GetValue(stack) as object[];

            if (internalArray == null)
                throw new InvalidOperationException("Stack-ის შიდა მასივი ვერ მოიძებნა.");

            Debug.WriteLine($"Count: {stack.Count}");
            Debug.WriteLine($"Array length: {internalArray.Length}");

            for (int i = 0; i < internalArray.Length; i++)
            {
                Debug.WriteLine($"place {i + 1}: {internalArray[i] ?? "null"}");
            }

            Debug.WriteLine($"Pushed {count} items.");
        }
        if (obj is MyStack mystack)
        {
            FieldInfo field = typeof(MyStack).GetField(
                "_array",
                BindingFlags.Instance | BindingFlags.NonPublic);

            object[] internalArray = field?.GetValue(mystack) as object[];

            if (internalArray == null)
                throw new InvalidOperationException("MyStack-ის შიდა მასივი ვერ მოიძებნა.");

            Debug.WriteLine($"Count: {mystack.Count}");
            Debug.WriteLine($"Array length: {internalArray.Length}");

            for (int i = 0; i < internalArray.Length; i++)
            {
                Debug.WriteLine($"place {i + 1}: {internalArray[i] ?? "null"}");
            }
        }
    }
}
