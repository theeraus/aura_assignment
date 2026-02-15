using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Infrastructure.Persistence.Configurations;

public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AppointmentDate)
            .IsRequired();

        builder.Property(a => a.StartTime)
            .IsRequired();

        builder.Property(a => a.EndTime)
            .IsRequired();

        builder.Property(a => a.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(20);

        builder.Property(a => a.Notes)
            .HasMaxLength(1000);

        // Optimistic Concurrency — PostgreSQL xmin system column
        builder.Property(a => a.RowVersion)
            .IsRowVersion();

        // Prevent double-booking: same branch + date + start time
        builder.HasIndex(a => new { a.BranchId, a.AppointmentDate, a.StartTime })
            .IsUnique();
    }
}
