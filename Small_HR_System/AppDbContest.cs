using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Small_HR_System
{
    public class AppDbContest : DbContext
    {
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=(localdb)\MSSQLLocalDB;Database=HRDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            {
                modelBuilder.Entity<Department>()
                    .Property(d => d.Name)
                    .IsRequired();

                modelBuilder.Entity<Department>()
                    .HasIndex(d => d.Name)
                    .IsUnique();

                modelBuilder.Entity<Employee>()
                    .Property(e => e.Name)
                    .IsRequired()
                    .HasMaxLength(100);

                modelBuilder.Entity<Employee>()
                    .Property(e => e.Salary)
                    .HasPrecision(18, 2);

                modelBuilder.Entity<Employee>()
                    .HasOne(e => e.Department)
                    .WithMany(d => d.Employees)
                    .HasForeignKey(e => e.DepartmentId);
                modelBuilder.Entity<Department>()
                    .HasData(new Department
                    {
                        ID = 1,
                        Name = "IT"
                    },
                   new Department {
                       ID= 2,
                       Name="HR"

                                   });
                modelBuilder.Entity<Employee>()
                    .HasData(
                    new Employee
                    {
                        ID = 1,
                        Name="Ali",
                        Salary=1000,
                        DepartmentId=1,
                        HireDate=new DateTime(2026,1,1),
                        IsActive=true,
                    },
                    new Employee
                    {
                        ID = 2,
                        Name = "salma",
                        Salary = 1200,
                        DepartmentId = 1,
                        HireDate = new DateTime(2026, 2, 1),
                        IsActive = true,
                    },
                     new Employee
                     {
                         ID = 3,
                         Name = "Amir",
                         Salary = 1400,
                         DepartmentId = 2,
                         HireDate = new DateTime(2026, 3, 1),
                         IsActive = false,
                     },
                     new Employee
                     {
                         ID = 4,
                         Name = "lina",
                         Salary = 1500,
                         DepartmentId = 2,
                         HireDate = new DateTime(2026, 4, 1),
                         IsActive = true,
                     },
                     new Employee
                     {
                         ID = 5,
                         Name = "Omr",
                         Salary = 1600,
                         DepartmentId = 1,
                         HireDate = new DateTime(2026, 5, 1),
                         IsActive = false,
                     }












                    );
            }
        }
    }
}
    
