using DataAccess.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Data
{
    public class AppDbContext : IdentityDbContext<AppUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // تنظیمات اضافی Fluent API اگر لازم بود اینجاست
            //builder.Entity<IdentityUser>(entity => entity.ToTable(name: "Users"));
            builder.Entity<AppUser>(entity => entity.ToTable(name: "AppUsers"));
            builder.Entity<IdentityRole>(entity => entity.ToTable(name: "Roles"));
            builder.Entity<IdentityUserRole<string>>(entity => entity.ToTable(name: "UserRoles"));
            builder.Entity<IdentityUserClaim<string>>(entity => entity.ToTable(name: "UserClaims"));
            builder.Entity<IdentityUserLogin<string>>(entity => entity.ToTable(name: "UserLogins"));
            builder.Entity<IdentityRoleClaim<string>>(entity => entity.ToTable(name: "RoleClaims"));
            builder.Entity<IdentityUserToken<string>>(entity => entity.ToTable(name: "UserTokens"));


            builder.Entity<AppUser>(entity =>
            {
                entity.HasIndex(e => e.PersonnelId)
                .IsUnique();

                entity.Property(e => e.PersonnelId)
                .IsRequired()
                .HasMaxLength(6);
            });

            // تنظیمات Contract
            builder.Entity<Contract>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.ContractNumber).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Party1).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Amount).HasColumnType("decimal(18,2)");
                entity.Property(e => e.Status).HasMaxLength(20);

                // ایندکس برای جستجوی بهتر
                entity.HasIndex(e => e.ContractNumber).IsUnique();
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.StartDate);
                entity.HasIndex(e => e.EndDate);
            });

            // تنظیمات ContractAttachment
            builder.Entity<ContractAttachment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.OriginalFileName).HasMaxLength(500);
                entity.Property(e => e.FileType).HasMaxLength(50);

                // رابطه با Contract
                entity.HasOne(e => e.Contract)
                      .WithMany(c => c.Attachments)
                      .HasForeignKey(e => e.ContractId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            builder.Entity<Supplement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.HasIndex(c => c.SupplementNumber).IsUnique();

                entity.Property(e => e.SupplementNumber)
                .IsRequired()
                .HasMaxLength(15);
            });
        }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ContractAttachment> ContractAttachments { get; set; }
        public DbSet<Customers> Customers { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Supplement> Supplements { get; set; }

        public DbSet<OldContracts> OldContracts { get; set; }
        //public DbSet<OldSupplements> OldSupplements { get; set; }


    }


    public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
    {
        public AppDbContext CreateDbContext(string[] args)
        {

            var optionBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionBuilder.UseSqlServer("Data Source=.;Initial Catalog=Contract_app_final;Integrated Security=True;Pooling=False;Encrypt=True;Trust Server Certificate=True;MultipleActiveResultSets=True");


            return new AppDbContext(optionBuilder.Options);
        }
    }
}
