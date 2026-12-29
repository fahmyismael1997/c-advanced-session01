using System;
using System.Collections.Generic;
using System.Text;

namespace c_advanced_session01
{
    internal interface IRepository<T>
    {
        public T Get(int id);
        public T Update(T entity);
        public T Delete(int id);
    }
}
