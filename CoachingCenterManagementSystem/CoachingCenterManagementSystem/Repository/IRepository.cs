using CoachingCenterManagementSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Repository
{
    public interface IRepository<T> where T : Person
    {
        void Add(T item);
        void Update(T item);
        void Remove(int id);
        T GetById(int id);
        IEnumerable<T> GetAll();
    }
}
