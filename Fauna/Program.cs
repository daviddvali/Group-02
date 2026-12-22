using System.Collections;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Menu menu = new Menu();

            foreach (var item in menu)
            {
                Console.WriteLine(item);
            }

            //IEnumerator enumerator = menu.GetEnumerator();
            //while (enumerator.MoveNext())
            //{
            //    Console.WriteLine(enumerator.Current);
            //}
            //enumerator.Reset();
            //while (enumerator.MoveNext())
            //{
            //    Console.WriteLine(enumerator.Current);
            //}
        }
    }

    public class Menu : IEnumerable
    {
        private string[] _items = { "mtsvadi", "khinkali", "satsivi", "lobiani", "mtsnili", "khachapuri", "mchadi" };

        public IEnumerator GetEnumerator()
        {
            return new MenuEnumerator(_items);
        }
    }

    public class MenuEnumerator : IEnumerator
    {
        private string[] _items;
        private int _position = -1;

        public MenuEnumerator(string[] items)
        {
            _items = items;
        }

        public bool MoveNext()
        {
            if (_position < _items.Length - 1)
            {
                _position++;
                return true;
            }
            return false;
        }

        public object Current
        {
            get
            {
                return _items[_position];
            }
        }

        public void Reset()
        {
            _position = -1;
        }
    }
}