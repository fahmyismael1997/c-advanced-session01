using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace c_advanced_session01
{
    internal class Container<T>
    {
        public T Item { get; set; }

        public void Add(T item)
        {
            Item = item;
        }

        public T Get()
        {
            return Item;
        }


    }
}
