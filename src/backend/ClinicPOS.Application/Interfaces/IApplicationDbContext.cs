using Microsoft.EntityFrameworkCore;
using ClinicPOS.Domain.Entities;

namespace ClinicPOS.Application.Interfaces;

/// <summary>
/// Abstraction over the EF Core DbContext so the Application layer
/// doesn't reference the Infrastructure layer directly.
/// </summary>
public interface IApplicationDbContext
{
    DbSet<Tenant> Tenants { get; }
    DbSet<Branch> Branches { get; }
    DbSet<User> Users { get; }
    DbSet<Patient> Patients { get; }
    DbSet<Appointment> Appointments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
