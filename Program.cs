using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace EFCorePractice
{
    public class Group
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<Student> Students { get; set; } = new();
    }

    public class Student
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string? Email { get; set; } 

        public int GroupId { get; set; }
        public Group Group { get; set; } = null!;
    }

    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students => Set<Student>();
        public DbSet<Group> Groups => Set<Group>();

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=StudentPractice10_Db;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Практична робота №10: Міграції та Життєвий цикл ===\n");

            using (var db = new AppDbContext())
            {
                Console.WriteLine("Створення початкових даних...");
                var gr = new Group { Name = "CS-201" };
                var st = new Student { FullName = "Михайло Грушевський", Age = 22, Email = "m.grush@uni.edu", Group = gr };
                
                db.Groups.Add(gr);
                db.Students.Add(st);
                
                Console.WriteLine($"Стан студента перед збереженням: {db.Entry(st).State}"); 
                db.SaveChanges();
            }

            using (var db = new AppDbContext())
            {
                var student = db.Students.First();
                student.Age = 23;
                
                Console.WriteLine($"Стан студента після зміни віку: {db.Entry(student).State}"); 
                db.SaveChanges();
                Console.WriteLine("Дані успішно оновлено через Change Tracking.");
            }
        }
    }
}