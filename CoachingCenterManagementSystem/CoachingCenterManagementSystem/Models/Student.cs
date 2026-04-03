using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Models
{
    public class Student : Person
    {
        public string Batch { get; set; }
        public string Course { get; set; }
        public override string PersonInfo()
        {
            return $"{base.PersonInfo()}, Course: {Course}, Batch: {Batch}";
        }

    }
}
