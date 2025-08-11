using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using HModule.Models;

namespace HModule
{
    public class ApplicationDbContext : IdentityDbContext<User>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Hostel> HMHostels { get; set; }
        public DbSet<User> HMUsers { get; set; }
        public DbSet<HostelAssignment> HMAssignments { get; set; }
        public DbSet<MonthlyStatus> HMMonthlyStatuses { get; set; }
        public DbSet<HostelChangeRequest> HMHostelChangeRequests { get; set; }
        public DbSet<MaintenanceRequest> HMMaintenanceRequests { get; set; }
        public DbSet<Notification> HMNotifications { get; set; }
        public DbSet<HostelContractHistory> HostelContractHistories { get; set; }
        public DbSet<FamilyHostel> FamilyHostels { get; set; }
        public DbSet<FamilyHostelAssignment> FamilyHostelAssignments { get; set; }
        public DbSet<FamilyMonthlyStatus> FamilyMonthlyStatuses { get; set; }
        public DbSet<PromotionDemotionRequest> PromotionDemotionRequests { get; set; }
        public DbSet<ContractHistory> ContractHistories { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<DesignationChangeRequest> DesignationChangeRequests { get; set; }
        public DbSet<FamilyNotification> FamilyNotifications { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hostel>().ToTable("HMHostels");
            modelBuilder.Entity<User>().ToTable("HMUsers");
            modelBuilder.Entity<HostelAssignment>().ToTable("HMAssignments");
            modelBuilder.Entity<MonthlyStatus>().ToTable("HMMonthlyStatuses");
            modelBuilder.Entity<HostelChangeRequest>().ToTable("HMHostelChangeRequests");
            modelBuilder.Entity<MaintenanceRequest>().ToTable("HMMaintenanceRequests");
            modelBuilder.Entity<Notification>().ToTable("HMNotifications");
            modelBuilder.Entity<HostelContractHistory>().ToTable("HostelContractHistories");
            modelBuilder.Entity<FamilyHostel>().ToTable("FamilyHostels");
            modelBuilder.Entity<FamilyHostelAssignment>().ToTable("FamilyHostelAssignments");
            modelBuilder.Entity<FamilyMonthlyStatus>().ToTable("FamilyMonthlyStatuses");
            modelBuilder.Entity<PromotionDemotionRequest>().ToTable("PromotionDemotionRequests");
            modelBuilder.Entity<ContractHistory>().ToTable("ContractHistories");
            modelBuilder.Entity<Designation>().ToTable("Designations");
            modelBuilder.Entity<DesignationChangeRequest>().ToTable("DesignationChangeRequests");

            modelBuilder.Entity<Hostel>()
                .HasKey(h => h.HostelId);

            modelBuilder.Entity<Hostel>()
                .HasMany(h => h.ContractHistory)
                .WithOne(h => h.Hostel)
                .HasForeignKey(h => h.HostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HostelAssignment>()
                .HasKey(a => a.AssignmentId);

            modelBuilder.Entity<HostelAssignment>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .HasPrincipalKey(u => u.Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HostelAssignment>()
                .HasOne(a => a.Hostel)
                .WithMany()
                .HasForeignKey(a => a.HostelId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HostelChangeRequest>()
                .HasKey(r => r.RequestId);

            modelBuilder.Entity<HostelChangeRequest>()
                .HasOne(r => r.CurrentHostel)
                .WithMany()
                .HasForeignKey(r => r.CurrentHostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<HostelChangeRequest>()
                .HasOne(r => r.RequestedHostel)
                .WithMany()
                .HasForeignKey(r => r.RequestedHostelId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<HostelChangeRequest>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasKey(m => m.MaintenanceId);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.Hostel)
                .WithMany()
                .HasForeignKey(m => m.HostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MaintenanceRequest>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MonthlyStatus>()
                .HasKey(m => m.StatusId);

            modelBuilder.Entity<MonthlyStatus>()
                .HasOne(m => m.Hostel)
                .WithMany()
                .HasForeignKey(m => m.HostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<MonthlyStatus>()
                .HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.EmployeeId)
                .HasPrincipalKey(u => u.Id)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Notification>()
                .HasKey(n => n.NotificationId);

            modelBuilder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.EmployeeId)
                .IsUnique();

            modelBuilder.Entity<HostelContractHistory>()
                .HasKey(h => h.Id);

            modelBuilder.Entity<FamilyHostel>()
                .HasKey(h => h.HostelId);

            modelBuilder.Entity<FamilyHostel>()
                .Property(h => h.RentAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<ContractHistory>()
                .HasKey(ch => ch.Id);

            modelBuilder.Entity<ContractHistory>()
                .HasOne(ch => ch.Hostel)
                .WithMany(h => h.ContractHistories)
                .HasForeignKey(ch => ch.HostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FamilyHostelAssignment>()
                .HasKey(a => a.AssignmentId);

            modelBuilder.Entity<FamilyHostelAssignment>()
                .Property(a => a.SlabAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<FamilyHostelAssignment>()
                .Property(a => a.EmployeeContribution)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<FamilyHostelAssignment>()
                .HasOne(a => a.User)
                .WithMany()
                .HasForeignKey(a => a.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FamilyHostelAssignment>()
                .HasOne(a => a.Hostel)
                .WithMany()
                .HasForeignKey(a => a.HostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FamilyMonthlyStatus>()
                .HasKey(s => s.StatusId);

            modelBuilder.Entity<FamilyMonthlyStatus>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<FamilyMonthlyStatus>()
                .HasOne(s => s.FamilyHostel)
                .WithMany()
                .HasForeignKey(s => s.FamilyHostelId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PromotionDemotionRequest>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<PromotionDemotionRequest>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Designation>()
                .HasKey(d => d.Name);

            modelBuilder.Entity<Designation>()
                .Property(d => d.SlabAmount)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<DesignationChangeRequest>()
                .HasKey(r => r.RequestId);

            modelBuilder.Entity<DesignationChangeRequest>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<User>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(u => u.SpouseEmployeeId)
                .HasPrincipalKey(u => u.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<User>()
                .HasOne<Designation>()
                .WithMany()
                .HasForeignKey(u => u.Designation)
                .HasPrincipalKey(d => d.Name)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Designation>().HasData(
                new Designation { Name = "Junior Assistant", SlabAmount = 5000, IsAboveManager = false },
                new Designation { Name = "Senior Assistant", SlabAmount = 5000, IsAboveManager = false },
                new Designation { Name = "Junior Officer", SlabAmount = 5000, IsAboveManager = false },
                new Designation { Name = "Deputy Manager", SlabAmount = 5000, IsAboveManager = false },
                new Designation { Name = "Manager", SlabAmount = 5000, IsAboveManager = true },
                new Designation { Name = "SM", SlabAmount = 6000, IsAboveManager = true },
                new Designation { Name = "CM", SlabAmount = 10000, IsAboveManager = true },
                new Designation { Name = "AGM", SlabAmount = 10000, IsAboveManager = true },
                new Designation { Name = "SR.AGM", SlabAmount = 15000, IsAboveManager = true },
                new Designation { Name = "DGM", SlabAmount = 15000, IsAboveManager = true },
                new Designation { Name = "SR.DGM", SlabAmount = 15000, IsAboveManager = true },
                new Designation { Name = "JGM", SlabAmount = 15000, IsAboveManager = true },
                new Designation { Name = "GM", SlabAmount = 18000, IsAboveManager = true },
                new Designation { Name = "SGM", SlabAmount = 18000, IsAboveManager = true },
                new Designation { Name = "VP", SlabAmount = 18000, IsAboveManager = true },
                new Designation { Name = "CGM", SlabAmount = 18000, IsAboveManager = true },
                new Designation { Name = "SVP", SlabAmount = 20000, IsAboveManager = true },
                new Designation { Name = "EVP", SlabAmount = 20000, IsAboveManager = true },
                new Designation { Name = "CEO", SlabAmount = 20000, IsAboveManager = true }
            );
        }
    }
}