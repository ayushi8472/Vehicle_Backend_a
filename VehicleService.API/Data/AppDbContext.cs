using Microsoft.EntityFrameworkCore;
using VehicleService.API.Models;

namespace VehicleService.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(
        DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    // USERS
    public DbSet<User> Users { get; set; }

    // OTP
    public DbSet<OtpVerification>
        OtpVerifications
    { get; set; }

    // VEHICLES
    public DbSet<Vehicle> Vehicles { get; set; }

    // SERVICE CATEGORIES
    public DbSet<ServiceCategory>
        ServiceCategories
    { get; set; }

    // BOOKINGS
    public DbSet<ServiceRequest>
        ServiceRequests
    { get; set; }

    // BOOKING STATUS HISTORY
    public DbSet<BookingStatusHistory>
        BookingStatusHistories
    { get; set; }

    // PARTNERS
    public DbSet<Partner> Partners { get; set; }

    // ADVERTISEMENTS
    public DbSet<Advertisement>
        Advertisements
    { get; set; }

    // PAYMENTS
    public DbSet<Payment> Payments { get; set; }

    // NOTIFICATIONS
    public DbSet<Notification>
        Notifications
    { get; set; }

    // REVIEWS
    public DbSet<Review> Reviews { get; set; }

    protected override void OnModelCreating(
        ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // USER
        // =========================

        modelBuilder.Entity<User>()
            .HasKey(x => x.Id);

        // =========================
        // OTP
        // =========================

        modelBuilder.Entity<OtpVerification>()
            .HasKey(x => x.Id);

        // =========================
        // VEHICLE
        // =========================

        modelBuilder.Entity<Vehicle>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Vehicle>()
            .HasOne(v => v.User)
            .WithMany(u => u.Vehicles)
            .HasForeignKey(v => v.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // SERVICE CATEGORY
        // =========================

        modelBuilder.Entity<ServiceCategory>()
            .HasKey(x => x.Id);

        // =========================
        // PARTNER
        // =========================

        modelBuilder.Entity<Partner>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Partner>()
            .HasOne(p => p.User)
            .WithMany()
            .HasForeignKey(p => p.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // SERVICE REQUEST
        // =========================

        modelBuilder.Entity<ServiceRequest>()
            .HasKey(x => x.Id);

        // USER RELATIONSHIP
        modelBuilder.Entity<ServiceRequest>()
            .HasOne(s => s.User)
            .WithMany()
            .HasForeignKey(s => s.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        // VEHICLE RELATIONSHIP
        modelBuilder.Entity<ServiceRequest>()
            .HasOne(s => s.Vehicle)
            .WithMany(v => v.ServiceRequests)
            .HasForeignKey(s => s.VehicleId)
            .OnDelete(DeleteBehavior.Restrict);

        // PARTNER RELATIONSHIP
        modelBuilder.Entity<ServiceRequest>()
            .HasOne(s => s.Partner)
            .WithMany(p => p.ServiceRequests)
            .HasForeignKey(s => s.PartnerId)
            .OnDelete(DeleteBehavior.SetNull);

        // SERVICE CATEGORY RELATIONSHIP
        modelBuilder.Entity<ServiceRequest>()
            .HasOne(s => s.ServiceCategory)
            .WithMany()
            .HasForeignKey(s => s.ServiceCategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // =========================
        // BOOKING STATUS HISTORY
        // =========================

        modelBuilder.Entity<BookingStatusHistory>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<BookingStatusHistory>()
            .HasOne(b => b.ServiceRequest)
            .WithMany(s => s.BookingStatusHistories)
            .HasForeignKey(b => b.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // ADVERTISEMENT
        // =========================

        modelBuilder.Entity<Advertisement>()
            .HasKey(x => x.Id);

        // =========================
        // PAYMENT
        // =========================

        modelBuilder.Entity<Payment>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Payment>()
            .HasOne(p => p.ServiceRequest)
            .WithMany(s => s.Payments)
            .HasForeignKey(p => p.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // NOTIFICATION
        // =========================

        modelBuilder.Entity<Notification>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Notification>()
            .HasOne(n => n.User)
            .WithMany()
            .HasForeignKey(n => n.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // =========================
        // REVIEW
        // =========================

        modelBuilder.Entity<Review>()
            .HasKey(x => x.Id);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.ServiceRequest)
            .WithMany(s => s.Reviews)
            .HasForeignKey(r => r.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Review>()
            .HasOne(r => r.User)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}