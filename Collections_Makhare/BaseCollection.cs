using System.Collections;

namespace List_Stack_Queue
{
    abstract class BaseCollection : ICollection
    {
        protected object[] _items;

        public BaseCollection()
        {
            _items = new object[4];
        }

        public int Count { get; protected set; }

        public virtual void CopyTo(Array array, int index)
        {

            ArgumentNullException.ThrowIfNull(array);
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (array.Length - index < Count)
                throw new ArgumentException("The number of elements in the source is greater than the available space from index to the end of the destination array.");
            
            for (int i = 0; i < Count; i++)
            {
                array.SetValue(_items[i], index + i);
            }
        }
        public virtual bool Contains(object? value)
        {
            for(int i = 0; i < Count; i++)
            {
                if (_items[i] == value)
                {
                    return true;
                }
            }
            return false;
        }
        public IEnumerator GetEnumerator()
        {
            return new MyArrayEnumerator(_items, Count);
        }
        public bool IsSynchronized => true;
        public object SyncRoot => this;

        protected static void ArrayResize(ref object?[] array, int newSize)
        {
            if (array.Length == newSize)
            {
                return;
            }

            object?[] temporary = new object?[newSize];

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

    class MyArrayEnumerator : IEnumerator
    {
        private readonly object?[] _items;
        private readonly int _count;
        private int _index;

        public MyArrayEnumerator(object?[] items, int count)
        {
            _items = items;
            _count = count;
            _index = -1;
        }

        public object? Current
        {
            get
            {
                if (_index < 0 || _index >= _count)
                {
                    throw new InvalidOperationException("Enumeration has either not started or has already finished.");
                }

                return _items[_index];
            }
        }
        public bool MoveNext() => ++_index < _count;

        public void Reset() => _index = -1;
    }
}
