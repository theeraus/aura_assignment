using ClinicPOS.Domain.Entities;
using ClinicPOS.Domain.Enums;
using ClinicPOS.Infrastructure.Persistence;
using System;
using System.Collections.Generic;

namespace ClinicPOS.Tests;

public static class SeedUtilities
{
    public static void InitializeDbForTests(ClinicPosDbContext db)
    {
        // Tenant A
        var tenantA = new Tenant { Id = Guid.NewGuid(), Name = "Alpha Clinic", CreatedAt = DateTime.UtcNow };
        // Tenant B
        var tenantB = new Tenant { Id = Guid.NewGuid(), Name = "Beta Clinic", CreatedAt = DateTime.UtcNow };

        db.Tenants.AddRange(tenantA, tenantB);

        // Branches
        var branchA = new Branch { Id = Guid.NewGuid(), TenantId = tenantA.Id, Name = "Alpha HQ" };
        var branchB = new Branch { Id = Guid.NewGuid(), TenantId = tenantB.Id, Name = "Beta HQ" };

        db.Branches.AddRange(branchA, branchB);

        // Users
        // Admin A (Tenant A)
        var userA = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenantA.Id,
            BranchId = branchA.Id,
            Email = "admin@alpha.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Alpha Admin",
            Role = UserRole.Admin // Removed IsActive
        };

        // Admin B (Tenant B)
        var userB = new User
        {
            Id = Guid.NewGuid(),
            TenantId = tenantB.Id,
            BranchId = branchB.Id,
            Email = "admin@beta.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            FullName = "Beta Admin",
            Role = UserRole.Admin // Removed IsActive
        };

        db.Users.AddRange(userA, userB);

        // Patients
        // Patient for Tenant A
        var patientA = new Patient
        {
            Id = Guid.NewGuid(),
            TenantId = tenantA.Id,
            BranchId = branchA.Id,
            Name = "Alice",
            LastName = "Alpha",
            PhoneNumber = "0811111111"
        };

        // Patient for Tenant B
        var patientB = new Patient
        {
            Id = Guid.NewGuid(),
            TenantId = tenantB.Id,
            BranchId = branchB.Id,
            Name = "Bob",
            LastName = "Beta",
            PhoneNumber = "0822222222"
        };

        db.Patients.AddRange(patientA, patientB);

        db.SaveChanges();
    }
}
