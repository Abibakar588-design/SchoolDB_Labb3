
using System;

namespace SchoolDB_Labb3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            StudentService students = new StudentService();
            StaffService staff = new StaffService();

            while (true)
            {
                Console.WriteLine("\n===== SCHOOL DATABASE =====");
                Console.WriteLine("1. Get all students");
                Console.WriteLine("2. Get students by class");
                Console.WriteLine("3. Add student");
                Console.WriteLine("4. Get all staff");
                Console.WriteLine("5. Get staff by category");
                Console.WriteLine("6. Add staff");
                Console.WriteLine("0. Exit");
                Console.Write("Choose option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        students.GetAllStudents();
                        break;
                    case "2":
                        students.GetStudentsByClass();
                        break;
                    case "3":
                        students.AddStudent();
                        break;
                    case "4":
                        staff.GetAllStaff();
                        break;
                    case "5":
                        staff.GetStaffByCategory();
                        break;
                    case "6":
                        staff.AddStaff();
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Invalid option.");
                        break;
                }
            }
        }
    }
}
