using Microsoft.EntityFrameworkCore;
using SignalOps.Domain.Entities;

namespace SignalOps.Infrastructure.Data;

public sealed class SignalOpsDbContext(DbContextOptions<SignalOpsDbContext> options) : DbContext(options)
{
    public DbSet<Device> Devices => Set<Device>();

    public DbSet<TelemetryReading> TelemetryReadings => Set<TelemetryReading>();

    public DbSet<AlertRule> AlertRules => Set<AlertRule>();

    public DbSet<AlertEvent> AlertEvents => Set<AlertEvent>();

    public DbSet<IngestionReceipt> IngestionReceipts => Set<IngestionReceipt>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Device>(entity =>
        {
            entity.HasKey(device => device.Id);
            entity.Property(device => device.Name).HasMaxLength(160).IsRequired();
            entity.Property(device => device.Site).HasMaxLength(160).IsRequired();
            entity.HasIndex(device => new { device.Site, device.Name }).IsUnique();
        });

        modelBuilder.Entity<TelemetryReading>(entity =>
        {
            entity.HasKey(reading => reading.Id);
            entity.Property(reading => reading.Value).HasPrecision(18, 4);
            entity.Property(reading => reading.MessageId).HasMaxLength(128).IsRequired();
            entity.HasIndex(reading => reading.MessageId).IsUnique();
            entity.HasIndex(reading => new { reading.DeviceId, reading.SensorType, reading.CapturedAt });
            entity.HasOne(reading => reading.Device)
                .WithMany(device => device.Readings)
                .HasForeignKey(reading => reading.DeviceId);
        });

        modelBuilder.Entity<AlertRule>(entity =>
        {
            entity.HasKey(rule => rule.Id);
            entity.Property(rule => rule.WarningThreshold).HasPrecision(18, 4);
            entity.Property(rule => rule.CriticalThreshold).HasPrecision(18, 4);
            entity.HasIndex(rule => new { rule.DeviceId, rule.SensorType, rule.IsEnabled });
            entity.HasOne(rule => rule.Device)
                .WithMany(device => device.AlertRules)
                .HasForeignKey(rule => rule.DeviceId);
        });

        modelBuilder.Entity<AlertEvent>(entity =>
        {
            entity.HasKey(alert => alert.Id);
            entity.Property(alert => alert.ObservedValue).HasPrecision(18, 4);
            entity.Property(alert => alert.Threshold).HasPrecision(18, 4);
            entity.Property(alert => alert.Summary).HasMaxLength(320).IsRequired();
            entity.HasIndex(alert => new { alert.Status, alert.Severity, alert.CreatedAt });
            entity.HasOne(alert => alert.Device)
                .WithMany()
                .HasForeignKey(alert => alert.DeviceId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(alert => alert.TelemetryReading)
                .WithMany()
                .HasForeignKey(alert => alert.TelemetryReadingId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IngestionReceipt>(entity =>
        {
            entity.HasKey(receipt => receipt.MessageId);
            entity.Property(receipt => receipt.MessageId).HasMaxLength(128);
            entity.HasOne(receipt => receipt.TelemetryReading)
                .WithMany()
                .HasForeignKey(receipt => receipt.TelemetryReadingId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
