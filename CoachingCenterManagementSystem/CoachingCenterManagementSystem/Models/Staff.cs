using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Models
{
    public class Staff : Person
    {
        public DateTime JoiningDate { get; set; }
        public int Salary { get; set; }
        public override string PersonInfo()
        {
            return $"{base.PersonInfo()}, Joining Date: {JoiningDate}, Salary: {Salary}";
        }
    }
}
