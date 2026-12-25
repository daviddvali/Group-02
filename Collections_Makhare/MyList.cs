using G02_Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace List_Stack_Queue
{
    class MyList : BaseCollection, IList
    {
        public int Add(object? value)
        {
            if (Count == _items.Length)
            {
                int newcapacity;

                if (_items.Length == 0)
                {
                    newcapacity = 4;
                }
                else
                {
                    newcapacity = _items.Length * 2;
                }

                ArrayResize(ref _items, newcapacity);
            }
            _items[Count] = value;
            Count++;
            return Count - 1;
        }

        public void Insert(int index, object? value)
        {
            if (index < 0 || index > Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            if (Count == _items.Length)
            {
                int newcapacity;
                if (_items.Length == 0)
                {
                    newcapacity = 4;
                }
                else
                {
                    newcapacity = _items.Length * 2;
                }
                Array.Resize(ref _items, newcapacity);
            }
            for (int i = Count; i > index; i--)
            {
                _items[i] = _items[i - 1];
            }
            _items[index] = value;
            Count++;
        }

        public void Remove(object? value)
        {
            int foundindex = -1;

            for (int i = 0; i < Count; i++)
            {
                if (_items[i] == value)
                {
                    foundindex = i;
                    break;
                }
            }

            if (foundindex == -1)
            {
                return;
            }
            for (int i = foundindex; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            Count--;
            _items[Count] = null;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
            for (int i = index; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            Count--;
            _items[Count] = null;
        }

        public void Clear()
        {
            for (int i = 0; i < Count; i++)
            {
                _items[i] = null;
            }
            Count = 0;
        }

        public override bool Contains(object? value)
        {
            return IndexOf(value) >= 0;
        }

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
            }
        }

        public bool IsFixedSize => false;
        public bool IsReadOnly => false;

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }
        }
    }
}
