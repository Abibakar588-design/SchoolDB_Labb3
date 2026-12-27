using System;
using System.Linq;

namespace SchoolDB_Labb3
{
    internal class StudentService
    {
        public void GetAllStudents()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                Console.WriteLine("1. Sort A-Ö");
                Console.WriteLine("2. Sort Ö-A");
                Console.Write("Choose sorting: ");

                string choice = Console.ReadLine();

                var students = context.Students.AsQueryable();

                if (choice == "1")
                    students = students.OrderBy(s => s.FirstName);
                else if (choice == "2")
                    students = students.OrderByDescending(s => s.FirstName);
                else
                {
                    Console.WriteLine("Invalid choice.");
                    return;
                }

                foreach (var student in students.ToList())
                {
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                }
            }
        }

        public void GetStudentsByClass()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                var classes = context.Classes.ToList();

                foreach (var schoolClass in classes)
                {
                    Console.WriteLine($"{schoolClass.Id}. {schoolClass.ClassName}");
                }

                Console.Write("Choose class ID: ");

                if (!int.TryParse(Console.ReadLine(), out int classId))
                {
                    Console.WriteLine("Invalid class ID.");
                    return;
                }

                if (!classes.Any(c => c.Id == classId))
                {
                    Console.WriteLine("Class not found.");
                    return;
                }

                Console.WriteLine("1. Sort A-Ö");
                Console.WriteLine("2. Sort Ö-A");
                Console.Write("Choose sorting: ");

                string choice = Console.ReadLine();

                var students = context.Students
                    .Where(s => s.ClassId == classId);

                if (choice == "1")
                    students = students.OrderBy(s => s.FirstName);
                else if (choice == "2")
                    students = students.OrderByDescending(s => s.FirstName);
                else
                {
                    Console.WriteLine("Invalid choice.");
                    return;
                }

                foreach (var student in students.ToList())
                {
                    Console.WriteLine($"{student.FirstName} {student.LastName}");
                }
            }
        }

        public void AddStudent()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                Console.Write("First name: ");
                string firstName = Console.ReadLine();

                Console.Write("Last name: ");
                string lastName = Console.ReadLine();

                Console.Write("Personal number: ");
                string personalNumber = Console.ReadLine();

                var classes = context.Classes.ToList();

                foreach (var schoolClass in classes)
                {
                    Console.WriteLine($"{schoolClass.Id}. {schoolClass.ClassName}");
                }

                Console.Write("Choose class ID: ");

                if (!int.TryParse(Console.ReadLine(), out int classId) ||
                    !classes.Any(c => c.Id == classId))
                {
                    Console.WriteLine("Invalid class ID.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName) ||
                    string.IsNullOrWhiteSpace(personalNumber))
                {
                    Console.WriteLine("All fields are required.");
                    return;
                }

                if (context.Students.Any(s => s.PersonalNumber == personalNumber))
                {
                    Console.WriteLine("Personal number already exists.");
                    return;
                }

                Student student = new Student
                {
                    FirstName = firstName,
                    LastName = lastName,
                    PersonalNumber = personalNumber,
                    ClassId = classId
                };

                context.Students.Add(student);
                context.SaveChanges();

                Console.WriteLine("Student added successfully!");
            }
        }
    }
}
