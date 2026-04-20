using System;
using System.Collections.Generic;
using System.Text;

namespace UniversityNotificationSystem
{
    internal class GenericRepository <T>
    {
        private List<T> _myList { get; set; }

        public void Add(T item)
        {
            _myList.Add(item);
        }

        public List<T> GetAll()
        {
            return _myList;
        }

        public GenericRepository()
        {
            _myList = new List<T> { };
        }

    }
}
