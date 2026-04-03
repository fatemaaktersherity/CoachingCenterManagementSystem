using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.Models
{
    public class Trainer : Person
    {
        public string SubjectName { get; set; }
        public string Experience { get; set; }
        public override string PersonInfo()
        {
            return $"{base.PersonInfo()}, Subject: {SubjectName}, Experience: {Experience}";
        }
    }
}
