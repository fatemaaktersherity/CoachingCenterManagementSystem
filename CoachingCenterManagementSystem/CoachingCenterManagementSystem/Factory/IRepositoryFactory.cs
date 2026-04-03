using CoachingCenterManagementSystem.Models;
using CoachingCenterManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Factory
{
    public interface IRepositoryfactory            
    {
        IRepository<T> CreateRepo<T>() where T : Person;
    }
}
