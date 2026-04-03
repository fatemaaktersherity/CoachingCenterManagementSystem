using CoachingCenterManagementSystem.Factory;
using CoachingCenterManagementSystem.Models;
using CoachingCenterManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem.CCMS_Test
{
    public class factory
    {
        public void Run(IRepositoryfactory item)
        {
            IRepository<Student> studentRepo = item.CreateRepo<Student>();
            studentRepo.Add(new Student { Id = 1, Name = "Riya", Age = 27, Batch = "Round-69", Course = "CS" });
            studentRepo.Add(new Student { Id = 2, Name = "Salma", Age = 25, Batch = "Round-70", Course = "JAVA" });
            studentRepo.Add(new Student { Id = 3, Name = "Keya", Age = 26, Batch = "Round-71", Course = "Oracle" });

            Console.WriteLine("\n---- All Students ----");
            studentRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Get By Student Id (2) ---");
            Console.WriteLine(studentRepo.GetById(2).PersonInfo());

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Add New Student ---");
            studentRepo.Add(new Student { Id = 4, Name = "Gunjon", Age = 23, Batch = "Round-69", Course = "CS" });
            studentRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Update Student Name & Age ---");
            Student student = studentRepo.GetById(4);
            student.Name = "Gunjon Ali";
            student.Age = 20;
            studentRepo.Update(student);
            Console.WriteLine(studentRepo.GetById(4).PersonInfo());

            Console.WriteLine("===================================================================================================");
            studentRepo.Remove(2);
            Console.WriteLine("\n--- Delete student Id 2 ---");
            studentRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            IRepository<Trainer> trainerRepo = item.CreateRepo<Trainer>();
            trainerRepo.Add(new Trainer { Id = 101, Name = "Mr. Rahim", Age = 34, SubjectName = "Physics", Experience = "4 years" });
            trainerRepo.Add(new Trainer { Id = 102, Name = "Mrs. Anowara", Age = 36, SubjectName = "Bangla", Experience = "6 years" });
            trainerRepo.Add(new Trainer { Id = 103, Name = "Mr. Rafiqul", Age = 38, SubjectName = "Chemistry", Experience = "3 years" });

            Console.WriteLine("\n--- All Trainers ---");
            trainerRepo.GetAll().ToList().ForEach(t => Console.WriteLine(t.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Add New Trainer ---");
            trainerRepo.Add(new Trainer { Id = 104, Name = "Ms. Fatema", Age = 32, SubjectName = "Math", Experience = "5 years" });
            trainerRepo.GetAll().ToList().ForEach(t => Console.WriteLine(t.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Get By Trainer Id (104) ---");
            Console.WriteLine(trainerRepo.GetById(104).PersonInfo());

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Update Trainer Name & Age ---");
            Trainer trainer = trainerRepo.GetById(104);
            trainer.Name = "Fatema Akter";
            trainer.Age = 25;
            trainerRepo.Update(trainer);
            Console.WriteLine(trainerRepo.GetById(104).PersonInfo());

            Console.WriteLine("===================================================================================================");
            trainerRepo.Remove(102);
            Console.WriteLine("\n--- Delete trainer Id 102 ---");
            trainerRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            IRepository<Staff> staffRepo = item.CreateRepo<Staff>();
            staffRepo.Add(new Staff { Id = 21, Name = "Mr. Sattar", Age = 28, JoiningDate = new DateTime(2026, 08, 09), Salary = 20000 });
            staffRepo.Add(new Staff { Id = 22, Name = "Ms Nadia", Age = 24, JoiningDate = new DateTime(2026, 02, 06), Salary = 17000 });
            staffRepo.Add(new Staff { Id = 23, Name = "Mr. Rahman", Age = 30, JoiningDate = new DateTime(2026, 04, 06), Salary = 45000 });

            Console.WriteLine("==========================================================================================================");
            Console.WriteLine("\n--- All Staff members ---");
            staffRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Add New Staff ---");
            staffRepo.Add(new Staff { Id = 24, Name = "Ms. Rina", Age = 23, JoiningDate = new DateTime(2025, 09, 05), Salary = 16000 });
            staffRepo.GetAll().ToList().ForEach(t => Console.WriteLine(t.PersonInfo()));

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Get By Staff Id (24) ---");
            Console.WriteLine(staffRepo.GetById(24).PersonInfo());

            Console.WriteLine("===================================================================================================");
            Console.WriteLine("\n--- Update staff by Name & Age ---");
            Staff staff = staffRepo.GetById(22);
            staff.Name = "Ms. Nadia Akter";
            staff.Age = 25;
            staffRepo.Update(staff);
            Console.WriteLine(staffRepo.GetById(22).PersonInfo());

            Console.WriteLine("===================================================================================================");
            staffRepo.Remove(23);
            Console.WriteLine("\n--- Delete Staff Id 23 ---");
            staffRepo.GetAll().ToList().ForEach(s => Console.WriteLine(s.PersonInfo()));

            Console.WriteLine("===================================================================================================");
        }
    }
}
