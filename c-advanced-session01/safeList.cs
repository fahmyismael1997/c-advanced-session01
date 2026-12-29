using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace c_advanced_session01
{
    internal class safeList<T>
    {
        private T[] list = Array.Empty<T>();


        public void Add(T item)
        {

            Array.Resize(ref list, list.Length + 1);
            list[list.Length - 1] = item;

        }

        public T Get(int index)
        {
            if (index < 0 || index >= list.Length)
            {
                return default;
            }
            return list[index];
        }

        public void PrintList()
        {
            foreach (var item in list)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine();
            Console.WriteLine("length is : "+list.Length);
        }
    }
}
