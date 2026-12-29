using System;
using System.Collections.Generic;
using System.Text;

 

using System.Collections;

namespace G02_Collections
{
   

   
    public class MyEnqueEnumerator : IEnumerator
    {
        private readonly object?[] _items;
        private readonly int _count;
        private int _position = -1;

        public MyEnqueEnumerator(object?[] items, int count)
        {
            _items = items;
            _count = count;
        }

        public bool MoveNext()
        {
            if (_position + 1 >= _count)
                return false;

            _position++;
            return true;
        }

        public object? Current
        {
            get
            {
                if (_position < 0 || _position >= _count)
                    throw new InvalidOperationException();

                return _items[_position];
            }
        }

        public void Reset() => _position = -1;
    }
}
