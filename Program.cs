
using System.Collections;
using System.Diagnostics.CodeAnalysis;



namespace ConsoleApp3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add("Anano");
            list.Add("Anuka");
            list.Add("Kristi");
            list.Insert(1, "Mariami");
            list.Add("Adolph");
            list.Add("David");
            list.Add("Luka");

            list[4] = "Stalini";

            //list.RemoveAt(4);
            while (list.Contains("Stalini"))
            {
                list.Remove("Stalini");
            }

            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine($"{i}: {list[i]}");
            }
        }
    }

    class MyList : IList
    {
        private object?[] _items;

        public MyList()
        {
            _items = new object?[5];
        }

        public int Add(object? value)
        {
            if(Count == _items.Length)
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
            if(Count == _items.Length)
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

            for(int i = Count; i > index; i--)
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

            if(foundindex == -1)
            {
                return;
            }
            for(int i = foundindex; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
                
            }
            Count--;
            _items[Count] = null;
        }

        public void RemoveAt(int index)
        {
           
           if(index < 0 || index >= Count)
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

        public bool Contains(object? value)
        {
           for(int i = 0; i < Count; i++)
            {
                if(_items[i] == value)
                {
                    return true;
                }
            }
            return false;

        }

        public int IndexOf(object? value)
        {
            for(int i = 0; i < Count; i++)
            {
                if (_items[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

        public int IndexOf(object? value, int startIndex)
        {
            if (startIndex < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(startIndex));
            }  
            for(int i = startIndex;i < Count; i++)
            {
                if (_items[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }
        public void CopyTo(Array array, int index)
        {
            throw new NotImplementedException();
        }

        public int Count { get; private set; }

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
    


    

