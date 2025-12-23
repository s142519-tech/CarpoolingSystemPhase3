using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CarpoolingSystemPhase3.Models;

public partial class CarpoolingDbContext : DbContext
{
    public CarpoolingDbContext()
    {
    }

    public CarpoolingDbContext(DbContextOptions<CarpoolingDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Ride> Rides { get; set; }

    public virtual DbSet<RideRequest> RideRequests { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserLogin> UserLogins { get; set; }

    public virtual DbSet<View_RideSummary> View_RideSummaries { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=(localdb)\\MSSQLLocalDB;Database=CarpoolingDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Ride>(entity =>
        {
            entity.HasKey(e => e.RideId).HasName("PK__Rides__C5B8C4F4EAB49174");

            entity.Property(e => e.RideId).ValueGeneratedNever();

            entity.HasOne(d => d.Driver).WithMany(p => p.Rides)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Rides_Driver");
        });

        modelBuilder.Entity<RideRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__RideRequ__33A8517A3AB46012");

            entity.Property(e => e.RequestId).ValueGeneratedNever();
            entity.Property(e => e.Status).HasDefaultValue("Pending");

            entity.HasOne(d => d.Passenger).WithMany(p => p.RideRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RideRequests_Passenger");

            entity.HasOne(d => d.Ride).WithMany(p => p.RideRequests)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RideRequests_Ride");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4CE7AF25AB");

            entity.Property(e => e.UserId).ValueGeneratedNever();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getdate())");
        });

        modelBuilder.Entity<UserLogin>(entity =>
        {
            entity.HasKey(e => e.LoginId).HasName("PK__UserLogi__4DDA281807D15407");

            entity.Property(e => e.LoginId).ValueGeneratedNever();

            entity.HasOne(d => d.User).WithMany(p => p.UserLogins)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_UserLogin_User");
        });

        modelBuilder.Entity<View_RideSummary>(entity =>
        {
            entity.ToView("View_RideSummary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
