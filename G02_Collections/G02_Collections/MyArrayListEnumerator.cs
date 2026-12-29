using System;
 

using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace G02_Collections
{
   

   
    public class MyArrayListEnumerator : IEnumerator
    {
        private object[] _array;

        private int _position = -1;
        private int _index;
        
        private readonly int _endIndex;
        private object? _currentElement;
        private readonly int _startIndex;
        private readonly bool _isArrayList;
        private static readonly object s_dummyObject = new object();

        public int _size => _array.Length;

        public MyArrayListEnumerator(object?[] array)
        {
            _array = array;
            _index = -1;
            //_version = list._version;
            //_isArrayList = (_array.GetType() == typeof(MyArrayList));
            _currentElement = s_dummyObject;
        }

        public bool MoveNext()
        {
            //if (_version != _list._version)
            //{
            //    throw new InvalidOperationException(SR.InvalidOperation_EnumFailedVersion);
            //}

            //if (_isArrayList)
            //{  // avoid calling virtual methods if we are operating on ArrayList to improve performance
            //    if (_index < _size - 1)
            //    {
            //        _currentElement = _array[++_index];
            //        return true;
            //    }
            //    else
            //    {
            //        _currentElement = s_dummyObject;
            //        _index = _size;
            //        return false;
            //    }
            //}
            //else
            //{
                if (_index < _size - 1)
                {
                    _currentElement = _array[++_index];
                    return true;
                }
                else
                {
                    _index = _size;
                    _currentElement = s_dummyObject;
                    return false;
                }
            //}
        }

        public object? Current
        {
            get
            {
                object? temp = _currentElement;
                if (s_dummyObject == temp)
                { // check if enumeration has not started or has terminated
                    if (_index == -1)
                    {
                        throw new InvalidOperationException("SR.InvalidOperation_EnumNotStarted");
                    }
                    else
                    {
                        throw new InvalidOperationException("SR.InvalidOperation_EnumEnded");
                    }
                }

                return temp;
            }
        }

        public void Reset()
        { 
        //{
        //    if (_version != _list._version)
        //    {
        //        throw new InvalidOperationException(SR.InvalidOperation_EnumFailedVersion);
        //    }

            _currentElement = s_dummyObject;
            _index = -1;
        }
    }

}
