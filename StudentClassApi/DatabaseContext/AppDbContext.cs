using Microsoft.EntityFrameworkCore;
using StudentClassApi.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StudentClassApi.DatabaseContext

{
   
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<ClassEntity> Classes { get; set; } = null!;
        public DbSet<StudentClass> StudentClasses { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

   
            modelBuilder.Entity<StudentClass>()
                .HasKey(sc => new { sc.StudentId, sc.ClassEntityId });

            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentClasses)
                .HasForeignKey(sc => sc.StudentId);

            modelBuilder.Entity<StudentClass>()
                .HasOne(sc => sc.ClassEntity)
                .WithMany(c => c.StudentClasses)
                .HasForeignKey(sc => sc.ClassEntityId);

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.PhoneNumber)
                .IsUnique();

            modelBuilder.Entity<Student>()
                .HasIndex(s => s.EmailId)
                .IsUnique();

            modelBuilder.Entity<ClassEntity>()
                .HasIndex(c => c.Name)
                .IsUnique();
        }
    }

}
