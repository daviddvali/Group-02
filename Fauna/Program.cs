using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using static System.Runtime.InteropServices.JavaScript.JSType;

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

        list.Insert(9, 99999999);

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

        Console.WriteLine($"Starting MyList testing for {count} iterations");

        stopwatch.Start();


 
        for (int i = 0; i < count; i++)
        {
             myList.Add(i);
            result2 += 1;

            


        }
        ;

        myList.Insert(9, 99999999);

        for (int i = 1; i < count + 1; i++)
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
        private object?[] _array;
         
        private int _size;
         public int Count => _size;

        private const int _defaultCapacity = 10;


        public MyList()
        {
            _array = new object[_defaultCapacity];
            _size = 0;
            

        }


 
        public int Add(object? value)
        {
             

            if ( _size == _array.Length)
            {
                object[]  newArray = new object[_array.Length * 2];

                Array.Copy(_array, newArray, _size);
                _array = newArray;
            }

            _array[_size++] = value;

            return _size;

        }

        public void Remove(object? obj)
        {
           
            int index = Array.IndexOf((Array)_array, obj, 0, _size);


            if (index >= 0)
                RemoveAt(index);


        }



        public void Insert(int index, object? value)
        {
            if (index < 0 || index > _size) throw new ArgumentOutOfRangeException(nameof(index));

            if ( _size == _array.Length)
            {
                object[]  newArray = new object[_array.Length * 2];

                Array.Copy(_array, newArray, _size);
                _array = newArray;
            }


            if (index < _size)
            {
                Array.Copy(_array, index, _array, index + 1, _size - index);
            }
            _array[index] = value;
            _size++;
        }

        

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _size) throw new ArgumentOutOfRangeException(nameof(index));

            _size--;
            if (index < _size)
            {
                Array.Copy(_array, index + 1, _array, index, _size - index);
            }
            _array[_size] = null;
             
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
            return Array.IndexOf((Array)_array, value, 0, _size);
        }

        public int IndexOf(object? value, int startIndex)
        {
            throw new NotImplementedException();
        }

        public void CopyTo(Array array, int index)
        {
            throw new NotImplementedException();
        }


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