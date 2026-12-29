using System.Collections;

namespace G02_Collections
{
    internal class Program
    {
        static void Main(string[] args)
        {

            

            //mystack.Push(1);
            //mystack.Pop();


            Queue queue = new Queue();
           
            ArrayList arrayList = new ArrayList();
            Stack stack = new Stack();



            MyArrayList myarraylist = new MyArrayList();
            MyQueue myqueue = new MyQueue();
            MyStack mystack = new MyStack();


            const int numberOfElements = 3;

            for (int i = 0; i < numberOfElements; i++)
            {
                myarraylist.Add(i);
                arrayList.Add(i);


                myqueue.Enqueue(i);
                queue.Enqueue(i);

                mystack.Push(i);
                stack.Push(i);

                
            }




            foreach (var item in mystack)
            {
                Console.WriteLine(item);
            }

            foreach (var item in stack)
            {
                Console.WriteLine(item);
            }

            foreach (var item in queue)
            {
                Console.WriteLine(item);
            }

            foreach (var item in myqueue)
            {
                Console.WriteLine(item);
            }



            foreach (var item in arrayList)
            {
                Console.WriteLine(item);
            }

            foreach (var item in myarraylist)
            {
                Console.WriteLine(item);
            }


           


        }
    }

    abstract class BaseCollection : ICollection
    {
        protected object[] _items;
        protected object?[] _array;
        protected int _head;
        protected int _tail;
        protected int _size;
        protected int _growFactor;
        protected int _version;

        protected const int MinimumGrow = 4;

        public virtual int Count
        {
            get
            {
                return _size;
            }
        }

        public BaseCollection()
        {

        }

        public bool Contains(object? item) => Array.IndexOf(_items, item, 0, _size) >= 0;

        public void CopyTo(Array array, int index)
        {
            throw new NotImplementedException();
        }

        public abstract IEnumerator GetEnumerator();






        public bool IsSynchronized => true;
        public object SyncRoot => this;

        protected static void ArrayResize(ref object[] array, int newSize)
        {
            object[] temporary = new object[newSize];

            int limit = array.Length;
            if (newSize < limit)
            {
                limit = newSize;
            }

            for (int i = 0; i < limit; i++)
            {
                temporary[i] = array[i];
            }

            array = temporary;
        }
    }


    class MyArrayList : BaseCollection, IList
    {
        private const int _defaultCapacity = 2;

        public MyArrayList()
        {
            _items = Array.Empty<object>();
        }
        public int Add(object? value)
        {
            if (_size == _items.Length)
            {
                EnsureCapacity(_size + 1);
            }
            _items[_size] = value;
            _version++;
            return _size++;

        }

        public void Insert(int index, object? value)
        {
            if (index < 0 || index > _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "SR.ArgumentOutOfRange_IndexMustBeLessOrEqual");
            }

            if (_size == _items.Length)
            {
                EnsureCapacity(_size + 1);
            }
            if (index < _size)
            {
                Array.Copy(_items, index, _items, index + 1, _size - index);
            }
            _items[index] = value;
            _size++;
            _version++;
        }

        public void Remove(object? obj)
        {
            int index = IndexOf(obj);
            if (index >= 0)
                RemoveAt(index);
        }

        public void RemoveAt(int index)
        {
            ValidateIndex(index);

            _size--;
            if (index < _size)
            {
                Array.Copy(_items, index + 1, _items, index, _size - index);
            }
            _items[_size] = null;
            _version++;
        }

        public void Clear()
        {
            for (int i = 0; i < Count; i++)
            {
                _items[i] = null;
            }
            _size = 0;
        }


        //todo: We need this method in the stack and queue as well.

        public int IndexOf(object? value)
        {
            return IndexOf(value, 0);
        }

        public int IndexOf(object? value, int startIndex)
        {
            ValidateIndex(startIndex);
            for (int i = startIndex; i < Count; i++)
            {
                if (Equals(_items[i], value))
                {
                    return i;
                }
            }
            return -1;
        }

        public object? this[int index]
        {
            get
            {
                ValidateIndex(index);
                return _items[index];
            }
            set
            {
                ValidateIndex(index);
                _items[index] = value;
                _version++;
            }
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;
        private void EnsureCapacity(int min)
        {
            if (_items.Length < min)
            {
                int newCapacity = _items.Length == 0 ? _defaultCapacity : _items.Length * 2;
                // Allow the list to grow to maximum possible capacity (~2G elements) before encountering overflow.
                // Note that this check works even when _items.Length overflowed thanks to the (uint) cast
                if ((uint)newCapacity > Array.MaxLength) newCapacity = Array.MaxLength;
                if (newCapacity < min) newCapacity = min;
                Capacity = newCapacity;
            }
        }
        public virtual int Capacity
        {
            get => _items.Length;
            set
            {
                if (value < _size)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "SR.ArgumentOutOfRange_SmallCapacity");
                }

                // We don't want to update the version number when we change the capacity.
                // Some existing applications have dependency on this.
                if (value != _items.Length)
                {
                    if (value > 0)
                    {
                        object[] newItems = new object[value];
                        if (_size > 0)
                        {
                            Array.Copy(_items, newItems, _size);
                        }
                        _items = newItems;
                    }
                    else
                    {
                        _items = new object[_defaultCapacity];
                    }
                }
            }
        }

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }

        public override IEnumerator GetEnumerator()
        {
            return new MyArrayListEnumerator(_items);

             

            //(MyArrayList list, int index, int count)
        }
    }




    class MyQueue : BaseCollection
    {

        public MyQueue()
        {
            _array = new object[2];
            _head = 0;
            _tail = 0;
            _size = 0;
            _growFactor = (int)(2.0 * 100);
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
            ThrowIfEmpty();

            object? removed = _array[_head];
            _array[_head] = null;
            _head = (_head + 1) % _array.Length;
            _size--;
            _version++;
            return removed;
        }

        public object Peek()
        {
            ThrowIfEmpty();

            return _array[_head];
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
        private void ThrowIfEmpty()
        {
            if (Count == 0)
                throw new InvalidOperationException("SR.InvalidOperation_EmptyStack");
        }

        public override IEnumerator GetEnumerator()
        {
            return new MyEnqueEnumerator(_array, _size);
        }

    }

    class MyStack : BaseCollection
    {
        private const int _defaultCapacity = 2;
        public MyStack()
        {
            _array = new object[_defaultCapacity];

        }


        public void Push(object obj)
        {
            if (_size == _array.Length)
            {
                object[] newArray = new object[2 * _array.Length];
                Array.Copy(_array, newArray, _size);
                _array = newArray;
            }
            _array[_size++] = obj;
            _version++;
        }

        public object Pop()
        {

            ThrowIfEmpty();

            object? obj = _array[--_size];
            _array[Count] = null;
            return obj;
        }

        public object Peek()
        {
            ThrowIfEmpty();
            return _array[Count - 1];
        }
        private void ThrowIfEmpty()
        {
            if (Count == 0)
                throw new InvalidOperationException("SR.InvalidOperation_EmptyStack");
        }
    

      public override IEnumerator GetEnumerator()
        {
            return new MyStackEnumerator(_array);
        }

        internal int EnumeratorVersion => _version;

        internal object[] GetArray() => _array;
        internal object? GetElementAt(int index)
        {
            return _array[index];
        }
        public int getSize() => _size;

    }
}



