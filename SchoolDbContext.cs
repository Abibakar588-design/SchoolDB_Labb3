using Microsoft.EntityFrameworkCore;

namespace SchoolDB_Labb3
{
    internal class SchoolDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Staff> Staff { get; set; }
        public DbSet<Class> Classes { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Grade> Grades { get; set; }

        protected override void OnConfiguring(
            DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=SchoolDB_Labb2;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>().ToTable("STUDENT");
            modelBuilder.Entity<Staff>().ToTable("Staff");
            modelBuilder.Entity<Class>().ToTable("Class");
            modelBuilder.Entity<Role>().ToTable("ROLE");
            modelBuilder.Entity<Course>().ToTable("Course");
            modelBuilder.Entity<Grade>().ToTable("Grade");
        }
    }
}