using System;
using System.Linq;

namespace SchoolDB_Labb3
{
    internal class StaffService
    {
        public void GetAllStaff()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                var staffMembers = context.Staff
                    .Join(context.Roles,
                        staff => staff.RoleId,
                        role => role.Id,
                        (staff, role) => new
                        {
                            staff.FirstName,
                            staff.LastName,
                            role.RoleName
                        })
                    .ToList();

                foreach (var staff in staffMembers)
                {
                    Console.WriteLine(
                        $"{staff.FirstName} {staff.LastName} - {staff.RoleName}");
                }
            }
        }

        public void GetStaffByCategory()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                var roles = context.Roles.ToList();

                foreach (var role in roles)
                {
                    Console.WriteLine($"{role.Id}. {role.RoleName}");
                }

                Console.Write("Choose category ID: ");

                if (!int.TryParse(Console.ReadLine(), out int roleId) ||
                    !roles.Any(r => r.Id == roleId))
                {
                    Console.WriteLine("Invalid category.");
                    return;
                }

                var staffMembers = context.Staff
                    .Where(s => s.RoleId == roleId)
                    .ToList();

                foreach (var staff in staffMembers)
                {
                    Console.WriteLine($"{staff.FirstName} {staff.LastName}");
                }
            }
        }

        public void AddStaff()
        {
            using (SchoolDbContext context = new SchoolDbContext())
            {
                Console.Write("First name: ");
                string firstName = Console.ReadLine();

                Console.Write("Last name: ");
                string lastName = Console.ReadLine();

                var roles = context.Roles.ToList();

                foreach (var role in roles)
                {
                    Console.WriteLine($"{role.Id}. {role.RoleName}");
                }

                Console.Write("Choose role ID: ");

                if (!int.TryParse(Console.ReadLine(), out int roleId) ||
                    !roles.Any(r => r.Id == roleId))
                {
                    Console.WriteLine("Invalid role.");
                    return;
                }

                if (string.IsNullOrWhiteSpace(firstName) ||
                    string.IsNullOrWhiteSpace(lastName))
                {
                    Console.WriteLine("All fields are required.");
                    return;
                }

                Staff staff = new Staff
                {
                    FirstName = firstName,
                    LastName = lastName,
                    RoleId = roleId
                };

                context.Staff.Add(staff);
                context.SaveChanges();

                Console.WriteLine("Staff member added successfully!");
            }
        }
    }
}