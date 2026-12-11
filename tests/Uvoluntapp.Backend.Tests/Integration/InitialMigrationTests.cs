using System.Linq;
using System.Threading.Tasks;
using System;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Uvoluntapp.Backend.Tests.Integration;

[Trait("Module", "Core")]
[Trait("Layer", "Integration")]
[Trait("HU", "Transversal")]
public sealed class InitialMigrationTests(PostgresFixture fixture) : IClassFixture<PostgresFixture>
{
    private static readonly string[] _expectedTables =
    [
        "users", "user_logins", "profiles", "careers", "auth_sessions", "account_approval_requests",
        "role_assignments", "admin_grant_requests", "admin_grant_approvals", "academic_periods",
        "programs", "media_assets", "enrollments", "activity_groups", "activities", "activity_reschedules", "audit_events",
        "password_recovery_tokens", "pending_email_verifications"
    ];

    [Fact]
    public async Task InitialCreateCreatesTheDomainTablesAndTheTwoSupportTables()
    {
        await using var context = fixture.CreateContext();
        var tables = await context.Database.SqlQueryRaw<string>("""
            SELECT table_name::text
            FROM information_schema.tables
            WHERE table_schema = 'public' AND table_type = 'BASE TABLE'
              AND table_name <> '__EFMigrationsHistory'
            """).ToListAsync();

        Assert.Equal(_expectedTables.Order(StringComparer.Ordinal), tables.Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task AllDomainColumnsUseSnakeCase()
    {
        await using var context = fixture.CreateContext();
        var invalidColumns = await context.Database.SqlQueryRaw<string>("""
            SELECT table_name || '.' || column_name
            FROM information_schema.columns
            WHERE table_schema = 'public' AND table_name <> '__EFMigrationsHistory'
              AND column_name !~ '^[a-z][a-z0-9]*(_[a-z0-9]+)*$'
            """).ToListAsync();

        Assert.Empty(invalidColumns);
    }
}
