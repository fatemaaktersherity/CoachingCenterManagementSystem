using CoachingCenterManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Repository
{
    public class GenericRepository<T> : IRepository<T> where T : Person
    {
        protected readonly List<T> _data = new List<T>();
        public void Add(T item) => _data.Add(item);
        public void Update(T item)
        {
            var existing = _data.FirstOrDefault(x => x.Id == item.Id);
            if (existing != null)
            {
                existing.Name = item.Name;
                existing.Age = item.Age;
            }
        }
        public void Remove(int id) => _data.RemoveAll(x => x.Id == id);
        public T GetById(int id) => _data.FirstOrDefault(x => x.Id == id);
        public IEnumerable<T> GetAll() => _data.AsEnumerable();
    }
}
