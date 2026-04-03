using CoachingCenterManagementSystem.CCMS_Test;
using CoachingCenterManagementSystem.Factory;
using CoachingCenterManagementSystem.Models;
using CoachingCenterManagementSystem.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CoachingCenterManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IRepositoryfactory repoFactory = new CoachingCenterFactory();
            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tFactory Pattern");
            Console.WriteLine("**********************************************************************");
            FactoryMethod test = new FactoryMethod(repoFactory);
            test.Run();

            Console.WriteLine("\n**********************************************************************");
            Console.WriteLine("\t\tMethod Pattern");
            Console.WriteLine("**********************************************************************");
            factory test2 = new factory();
            test2.Run(repoFactory);
            Console.WriteLine("\n**********************************************************************");
            Console.WriteLine("\t\tEnd");

            Console.ReadKey();
        }
    }
}