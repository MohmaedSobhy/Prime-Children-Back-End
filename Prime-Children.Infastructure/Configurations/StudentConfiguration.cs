using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Prime_Children.Infastructure.Configurations
{
    public class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
           builder.HasKey(x => x.Id);
           builder.HasOne(s => s.parent)
                .WithMany(p => p.students)
                .HasForeignKey(s => s.ParentId);

          builder.HasOne(s => s.BranchNursery)
                .WithMany(b => b.Students) 
                .HasForeignKey(s => s.BranchNurseryId)
                .OnDelete(DeleteBehavior.Restrict);

         builder.HasMany(s => s.Naps)      
           .WithOne(n => n.Student)   
           .HasForeignKey(n => n.StudentId)
           .OnDelete(DeleteBehavior.Cascade);

          builder.HasMany(s => s.BathRoomLogs)
           .WithOne(b => b.Student)
           .HasForeignKey(b => b.StudentId)
           .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
