using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using ClinicPOS.Domain.Entities;
using ClinicPOS.Domain.Enums;
using ClinicPOS.Infrastructure.Persistence;

namespace ClinicPOS.Infrastructure.Services;

/// <summary>
/// Seeds initial data on startup. Idempotent — checks if tenants already exist.
/// Creates 2 Tenants, 2 Branches each, 3 Users per Tenant, 10 Patients per Tenant.
/// </summary>
public static class DataSeeder
{
    public static async Task SeedAsync(ClinicPosDbContext db, ILogger logger)
    {
        // Skip if already seeded (check for any tenant)
        if (await db.Tenants.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        logger.LogInformation("Seeding database...");

        // ── Tenants ──────────────────────────────────────────────────────
        var tenantA = new Tenant { Id = Guid.Parse("a0000000-0000-0000-0000-000000000001"), Name = "Clinic Alpha", IsActive = true };
        var tenantB = new Tenant { Id = Guid.Parse("b0000000-0000-0000-0000-000000000002"), Name = "Clinic Beta", IsActive = true };

        db.Tenants.AddRange(tenantA, tenantB);

        // ── Branches ─────────────────────────────────────────────────────
        var branches = new List<Branch>
        {
            new() { Id = Guid.Parse("a1000000-0000-0000-0000-000000000001"), Name = "Alpha - Main Branch", Address = "123 Main St", Phone = "02-111-1111", TenantId = tenantA.Id },
            new() { Id = Guid.Parse("a1000000-0000-0000-0000-000000000002"), Name = "Alpha - Downtown Branch", Address = "456 Downtown Ave", Phone = "02-111-2222", TenantId = tenantA.Id },
            new() { Id = Guid.Parse("b1000000-0000-0000-0000-000000000001"), Name = "Beta - Central Branch", Address = "789 Central Blvd", Phone = "02-222-1111", TenantId = tenantB.Id },
            new() { Id = Guid.Parse("b1000000-0000-0000-0000-000000000002"), Name = "Beta - Eastside Branch", Address = "321 East Rd", Phone = "02-222-2222", TenantId = tenantB.Id },
        };

        db.Branches.AddRange(branches);

        // ── Users (Password: Password123!) ───────────────────────────────
        var passwordHash = BCrypt.Net.BCrypt.HashPassword("Password123!");

        var users = new List<User>
        {
            // Tenant A users
            new() { Id = Guid.Parse("a2000000-0000-0000-0000-000000000001"), Email = "admin@alpha.com", FullName = "Alpha Admin", PasswordHash = passwordHash, Role = UserRole.Admin, TenantId = tenantA.Id, BranchId = branches[0].Id },
            new() { Id = Guid.Parse("a2000000-0000-0000-0000-000000000002"), Email = "user@alpha.com", FullName = "Alpha User", PasswordHash = passwordHash, Role = UserRole.User, TenantId = tenantA.Id, BranchId = branches[0].Id },
            new() { Id = Guid.Parse("a2000000-0000-0000-0000-000000000003"), Email = "viewer@alpha.com", FullName = "Alpha Viewer", PasswordHash = passwordHash, Role = UserRole.Viewer, TenantId = tenantA.Id, BranchId = branches[1].Id },
            // Tenant B users
            new() { Id = Guid.Parse("b2000000-0000-0000-0000-000000000001"), Email = "admin@beta.com", FullName = "Beta Admin", PasswordHash = passwordHash, Role = UserRole.Admin, TenantId = tenantB.Id, BranchId = branches[2].Id },
            new() { Id = Guid.Parse("b2000000-0000-0000-0000-000000000002"), Email = "user@beta.com", FullName = "Beta User", PasswordHash = passwordHash, Role = UserRole.User, TenantId = tenantB.Id, BranchId = branches[2].Id },
            new() { Id = Guid.Parse("b2000000-0000-0000-0000-000000000003"), Email = "viewer@beta.com", FullName = "Beta Viewer", PasswordHash = passwordHash, Role = UserRole.Viewer, TenantId = tenantB.Id, BranchId = branches[3].Id },
        };

        db.Users.AddRange(users);

        // ── Patients (10 per tenant, random branch assignment) ───────────
        var random = new Random(42); // deterministic seed for reproducibility
        var firstNames = new[] { "James", "Sophia", "Liam", "Emma", "Noah", "Olivia", "Ethan", "Ava", "Mason", "Isabella" };
        var lastNames = new[] { "Smith", "Johnson", "Williams", "Brown", "Jones", "Garcia", "Miller", "Davis", "Rodriguez", "Martinez" };

        var patients = new List<Patient>();

        // Tenant A patients
        for (int i = 0; i < 10; i++)
        {
            var branchIdx = random.Next(0, 2); // Alpha branches: index 0-1
            patients.Add(new Patient
            {
                Name = firstNames[i],
                LastName = lastNames[i],
                PhoneNumber = $"08{i}0-{100 + i:000}-{1000 + i:0000}",
                TenantId = tenantA.Id,
                BranchId = branches[branchIdx].Id
            });
        }

        // Tenant B patients
        for (int i = 0; i < 10; i++)
        {
            var branchIdx = random.Next(2, 4); // Beta branches: index 2-3
            patients.Add(new Patient
            {
                Name = firstNames[9 - i],
                LastName = lastNames[9 - i],
                PhoneNumber = $"09{i}0-{200 + i:000}-{2000 + i:0000}",
                TenantId = tenantB.Id,
                BranchId = branches[branchIdx].Id
            });
        }

        db.Patients.AddRange(patients);

        await db.SaveChangesAsync();

        logger.LogInformation("Database seeded successfully: 2 Tenants, 4 Branches, 6 Users, 20 Patients");
    }
}
