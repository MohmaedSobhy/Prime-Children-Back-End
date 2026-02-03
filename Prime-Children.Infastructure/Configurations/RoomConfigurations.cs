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
    public class RoomConfigurations : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
           
            builder.HasOne(r => r.Branch)
                   .WithMany(b => b.Rooms) 
                   .HasForeignKey(r => r.BranchNurseryId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
