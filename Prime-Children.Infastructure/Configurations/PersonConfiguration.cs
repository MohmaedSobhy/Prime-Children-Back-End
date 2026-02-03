using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prime_Children.Data.Entity;
using Prime_Children_Data.Entity;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Prime_Children.Infastructure.Configurations
{
    public class PersonConfiguration : IEntityTypeConfiguration<Person>
    {
        public void Configure(EntityTypeBuilder<Person> builder)
        {

            builder
                 .HasOne(p => p.Branch)
                 .WithMany(m=>m.Members)
                 .HasForeignKey(p => p.BranchNurseryId)
                 .OnDelete(DeleteBehavior.Restrict);
           builder
                .HasMany(p => p.Notes)
                .WithOne(n => n.Person)
                .HasForeignKey(n => n.PersonId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
