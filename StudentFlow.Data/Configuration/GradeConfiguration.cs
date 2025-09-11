using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StudentFlow.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentFlow.Data.Configuration
{
    public class GradeConfiguration : IEntityTypeConfiguration<StudentGrade>
    {
        public void Configure(EntityTypeBuilder<StudentGrade> builder)
        {
            builder.ToTable("StudentGrades");

            builder.HasKey(g => g.Id);

            builder.Property(g => g.ExamType)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(g => g.Score)
                .HasPrecision(5, 2);

            builder.Property(g => g.Weight)
                .HasPrecision(5, 2);

            builder.HasOne(g => g.Student)
                .WithMany(s => s.StudentGrade)
                .HasForeignKey(g => g.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(g => g.Course)
                .WithMany(c => c.StudentGrades)
                .HasForeignKey(g => g.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
