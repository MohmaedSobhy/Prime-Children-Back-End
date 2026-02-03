using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Prime_Children.Data.Entity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Prime_Children.Infastructure.Configurations
{
    public class BranchNurseryConfigurations : IEntityTypeConfiguration<BranchNursery>
    {
        public void Configure(EntityTypeBuilder<BranchNursery> builder)
        {
            // One manager manages one branch, deletion restricted
            builder
                .HasOne(b => b.BranchManager)
                .WithOne()
                .HasForeignKey<BranchNursery>(b => b.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Branch → Nursery (one-to-many)
            builder
                .HasOne(b => b.Nursery)
                .WithMany(n => n.Branches)
                .HasForeignKey(b => b.MainNurseryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
