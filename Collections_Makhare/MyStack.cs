using G02_Collections;
using System;
using System.Collections.Generic;
using System.Text;

namespace List_Stack_Queue
{
    class MyStack : BaseCollection
    {
        public void Push(object item)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }

            _items[Count] = item;
            Count++;
        }
        public object Pop()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }
            Count--;
            object item = _items[Count];
            _items[Count] = null!;
            return item;
        }

        public object Peek()
        {
            if (Count == 0)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return _items[Count - 1];
        }

        public override void CopyTo(Array array, int index)
        {
            ArgumentNullException.ThrowIfNull(array);
            ArgumentNullException.ThrowIfNull(array);
            if (index < 0)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (array.Length - index < Count)
                throw new ArgumentException("The number of elements in the source is greater than the available space from index to the end of the destination array.");
            for(int i = 0; i < Count; i++)
            {
                array.SetValue(_items[Count - 1 - i], index + i);
            }
        }
    }
}
