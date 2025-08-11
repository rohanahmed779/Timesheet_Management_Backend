using Microsoft.EntityFrameworkCore;
using Timesheet_Management_System.Models.Entities;

namespace Timesheet_Management_System.Data
{
    public class DBtimesheet : Microsoft.AspNetCore.Identity.EntityFrameworkCore.IdentityDbContext<ApplicationUser>
    {
        public DBtimesheet(DbContextOptions<DBtimesheet> options) : base(options)
        {
        }
        public DbSet<Client> Clients { get; set; }
        public DbSet<HourType> Hours { get; set; }
        public DbSet<TSEntry> TSEntries { get; set; }
        public DbSet<Timesheet> Timesheets { get; set; }

        protected override void OnModelCreating(ModelBuilder ModelBuilder)
        {
            base.OnModelCreating(ModelBuilder);

            ModelBuilder.Entity<Timesheet>()
                .HasOne(f => f.Freelancer)
                .WithMany(t => t.CreateTS)
                .HasForeignKey(t => t.FreelancerId);

            ModelBuilder.Entity<Timesheet>()
                .HasMany(t => t.Entries)
                .WithOne(u => u.Timesheet_Nav)
                .HasForeignKey(f => f.Timesheet_ID);

            ModelBuilder.Entity<TSEntry>()
            .HasOne(t => t.Client_Nav)
            .WithMany(u => u.ClientEntries)
            .HasForeignKey(f => f.Client_ID);

            ModelBuilder.Entity<TSEntry>()
                .HasOne(t => t.HourType_Nav)
                .WithMany(u => u.HourEntries)
                .HasForeignKey(f => f.HourType_ID);


            ModelBuilder.Entity<Client>().HasData(
                new Client { Client_ID = 1, Client_Name = "Melior ITS" },
                new Client { Client_ID = 2, Client_Name = "Emumba" },
                new Client { Client_ID = 3, Client_Name = "JazzCash" },
                new Client { Client_ID = 4, Client_Name = "Array1" },
                new Client { Client_ID = 5, Client_Name = "Devsinc" },
                new Client { Client_ID = 6, Client_Name = "Netsol" }
            );

            ModelBuilder.Entity<HourType>().HasData(
                new HourType { HourType_ID = 1, HourType_Name = "Regular" },
                new HourType { HourType_ID = 2, HourType_Name = "Overtime" }
            );
        }
    }
}
        




    

