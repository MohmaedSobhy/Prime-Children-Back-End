using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Configurations
{
    public class AttendancesConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.HasKey(a => a.Id);
            builder
               .HasOne(a => a.Student)
               .WithMany(s => s.Attendances)
               .HasForeignKey(a => a.StudentId)
               .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Teacher)
                   .WithMany(t => t.Attendances)
                   .HasForeignKey(a => a.TeacherId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.TeacherId, a.Date })
                   .IsUnique()
                   .HasFilter("[TeacherId] IS NOT NULL");

            builder.HasIndex(a => new { a.StudentId, a.Date })
                   .IsUnique()
                   .HasFilter("[StudentId] IS NOT NULL");

            builder.Property(a => a.AttendanceFor)
                   .HasConversion<int>();

            builder.Property(a => a.Status)
                   .HasConversion<int>();
        }
    }
}
