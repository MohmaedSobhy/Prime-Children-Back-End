using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace Prime_Children.Infastructure.Configurations
{
    public class NurseryConfiguration: IEntityTypeConfiguration<MainNursery>
    {
        public void Configure(EntityTypeBuilder<MainNursery> builder)
        {
            builder.HasIndex(n => n.TitleAR)
                   .IsUnique();
            builder.HasIndex(n => n.TitleEN)
                   .IsUnique();
            
            builder.HasOne(n => n.HeadManager)
                   .WithOne() 
                   .HasForeignKey<MainNursery>(n => n.HeadManagerId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(n => n.Branches)
               .WithOne(b => b.Nursery)
               .HasForeignKey(b => b.MainNurseryId);
        }

    }
}
