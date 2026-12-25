using G02_Collections;
namespace List_Stack_Queue
{
    class MyQueue : BaseCollection
    {

        public int head = 0;
        public void Enqueue(object item)
        {
            if (Count == _items.Length)
            {
                ArrayResize(ref _items, _items.Length * 2);
            }
            _items[Count] = item;
            Count++;
        }

        public object Dequeue()
        {
            if (Count == 0)
                throw new InvalidOperationException("Queue is empty.");

            object? item = _items[head];
            _items[head] = null;
            head++;
            Count--;
            return item!;
        }

        public object Peek()
        {
            if (_items.Length == 0)

            {

                throw new InvalidOperationException("Stack is empty.");

            }

            return _items[0];

        }
    }

}
