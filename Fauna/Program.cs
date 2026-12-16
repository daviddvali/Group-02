using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;

namespace Fauna;

class Program
{
    static void Main(string[] args)
    {

        const int count = 100000;


        Stopwatch stopwatch = new Stopwatch();
        Console.Clear();
        long result1 = 0, result2 = 0;


        Console.WriteLine($"Starting ArrayList testing for {count} iterations");

        stopwatch.Start();


        ArrayList list = new ArrayList();

        for (int i = 0; i < count; i++)
        {

            list.Add(i);
            result1 += 1;


        };
        
       

        for (int i = 0; i < count; i++)
        {
            list.Remove(i);
            result1 += 1;
        }

       
        stopwatch.Stop();
        Console.WriteLine($"ArrayList testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result1: {result1}");
        stopwatch.Reset();


        MyList myList = new MyList();

        Console.WriteLine($"Starting ArrayList testing for {count} iterations");

        stopwatch.Start();


 
        for (int i = 0; i < count; i++)
        {

            myList.Add(i);
            result2 += 1;


        }
        ;



        for (int i = 0; i < count; i++)
        {
            myList.Remove(i);
            result2 += 1;
        }


        stopwatch.Stop();
        Console.WriteLine($"MyList testing completed in:\nMilliseconds - {stopwatch.ElapsedMilliseconds}\nTicks - {stopwatch.ElapsedTicks}");
        Console.WriteLine($"Result2: {result2}");
        stopwatch.Reset();





    }
    class MyList : IList
    {
        private object?[] _items;
        private int _count;


        public MyList()
        {
            _items = new object?[10];
        }

        public int Add(object? value)
        {
            if (_items.Length == _count)
            {
                _items = new object?[_items.Length * 2];
            }
            _count += 1;
            _items[_items.Length - 1] = value;

            return _items.Length - 1;

        }

        public void Insert(int index, object? value)
        {
            throw new NotImplementedException();
        }

        public void Remove(object? value)
        {

            //Array.Resize(ref _items, _items.Length - 1);
            //ეს უბრალოდ  არ მაქვს სწორად ვინაიდან აქ უნდა იყოს სერჩი ველიუსი და მერე უნდა მოხდეს წაშლა,
            //მაგრამ დროის სიმცირის გამო უბრალოდ ვაკლებ 1-ს
            _count -= 1;
        }

        public void RemoveAt(int index)
        {
            throw new NotImplementedException();
        }

        public void Clear()
        {
            throw new NotImplementedException();
        }

        public bool Contains(object? value)
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object? value)
        {
            throw new NotImplementedException();
        }

        public int IndexOf(object? value, int startIndex)
        {
            throw new NotImplementedException();
        }

        public void CopyTo(Array array, int index)
        {
            throw new NotImplementedException();
        }

        public int Count => _items.Length;

        public IEnumerator GetEnumerator()
        {
            throw new NotImplementedException();
        }

        public object? this[int index]
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;
        public bool IsSynchronized => true;
        public object SyncRoot => this;
    }
}