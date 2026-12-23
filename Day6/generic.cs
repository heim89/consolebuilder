
using System;

namespace Generics
{
    public class Program
    {
        public static void Main()
        {
            // Generic class with integer type
            var intStore = new DataStore<int>();

            intStore.Save(42);

            Console.WriteLine("Integer Value: " + intStore.Load());

            // Generic class with string type
            var stringStore = new DataStore<string>();

            stringStore.Save("Hello Generics");

            Console.WriteLine("String Value: " + stringStore.Load());
        }
    }

    // Generic Class Example
    public class DataStore<T>
    {
        private T _data = default!;

        public void Save(T item)
        {
            _data = item;
        }

        public T Load()
        {
            return _data;
        }
    }

    // Inheriting a generic class
    public class GenericsTest : DataStore<string>
    {
        public GenericsTest()
        {
        }
    }
}
