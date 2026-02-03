using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Prime_Children.Data.Entity;
using Prime_Children.Infastructure.Configurations;
using Prime_Children_Data.Entity;
using System.Reflection.Emit;
namespace Prime_Children_Infastructure.Data_Base
{
    public class PrimeChildrenDB : IdentityDbContext<Person>
    {
        public PrimeChildrenDB(DbContextOptions<PrimeChildrenDB> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new StudentConfiguration());
            builder.ApplyConfiguration(new NurseryConfiguration());
            builder.ApplyConfiguration(new PersonConfiguration());
            builder.ApplyConfiguration(new BranchNurseryConfigurations());
            builder.ApplyConfiguration(new AttendancesConfiguration());
            builder.ApplyConfiguration(new RoomConfigurations());

            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens");

        }


        public DbSet<Person> Persons { get; set; }
        public DbSet<MainNursery> MainNurseries { get; set; }
        public DbSet<HeadManager> HeadManagers { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Nap> Naps { get; set; }
        public DbSet<BathRoom> BathRooms { get; set; }

    }
}
