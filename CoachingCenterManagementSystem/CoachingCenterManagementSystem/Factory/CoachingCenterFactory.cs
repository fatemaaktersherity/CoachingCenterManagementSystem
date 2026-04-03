using CoachingCenterManagementSystem.Models;
using CoachingCenterManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Factory
{
    public class CoachingCenterFactory : IRepositoryfactory
    {
        public IRepository<T> CreateRepo<T>() where T : Person
        {
            return new GenericRepository<T>();
        }
    }
}
