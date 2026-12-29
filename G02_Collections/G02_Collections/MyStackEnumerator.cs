using System;
using System.Collections.Generic;
using System.Text;

 

using System.Collections;

namespace G02_Collections
{
   

   
    public class MyStackEnumerator : IEnumerator
    {
        private readonly object[] _array;
        private int _index;
        private int _size;
        private object? _currentElement;

        internal MyStackEnumerator(object?[] array)
        {
            //_array = stack.GetArray();
            //_size = stack.getSize();
            _array = array;
            _size = array.Length;
            _index = -2;
            _currentElement = null;
        }

        public object Clone() => MemberwiseClone();

        public bool MoveNext()
        {
            bool retval;
            //if (_version != _stack._version) throw new InvalidOperationException(SR.InvalidOperation_EnumFailedVersion);
            if (_index == -2)
            {  // First call to enumerator.
                _index = _size - 1;
                retval = (_index >= 0);
                if (retval)
                    _currentElement = _array[_index];
                return retval;
            }
            if (_index == -1)
            {  // End of enumeration.

                return false;
            }

            retval = (--_index >= 0);
            if (retval)
                _currentElement = _array[_index];
            else
                _currentElement = null;
            return retval;
        }

        public object? Current
        {
            get
            {
                if (_index == -2) throw new InvalidOperationException("SR.InvalidOperation_EnumNotStarted");
                if (_index == -1) throw new InvalidOperationException("SR.InvalidOperation_EnumEnded");
                return _currentElement;
            }
        }

        public void Reset()
        {
            _index = -2;
            _currentElement = null;
        }
    }
}
