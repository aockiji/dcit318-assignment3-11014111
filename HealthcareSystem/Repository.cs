using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthcareSystem
{
    internal class Repository<T>
    {
        List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
        }
        public List<T> GetAll()
        {
            return items;
        }
        public T? GetById(Func<T, bool> predicate)
        {
            return items.FirstOrDefault(predicate);
        }
        public bool Remove(Func<T, bool> Predicate)
        {
            var item = items.FirstOrDefault(Predicate);
            if (item != null)
            {
                items.Remove(item);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
    
}
