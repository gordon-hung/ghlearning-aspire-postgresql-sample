using Aspire.PostgreSQLSample.MigrationEntry.Entities;
using Aspire.PostgreSQLSample.Migrations;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Aspire.PostgreSQLSample.Repositories.UnitTest;

public class MigrationsUnitTest
{
	[Fact]
	public void RuntimeModel_HasNoPendingModelChanges()
	{
		// Mirrors the RESTful app (AddNpgsqlDbContext + UseSnakeCaseNamingConvention), which calls Database.Migrate() at startup.
		// EF Core 9+ throws on Migrate() when the model has changes that no migration covers.
		var options = new DbContextOptionsBuilder<PostgresContext>()
			.UseNpgsql("Host=localhost;Database=sample")
			.UseSnakeCaseNamingConvention()
			.Options;
		using var context = new PostgresContext(options);

		Assert.NotEmpty(context.Database.GetMigrations());
		Assert.False(context.Database.HasPendingModelChanges());
	}

	[Fact]
	public void DesignTimeContext_GeneratesTheUpAndDownScripts()
	{
		// Generating SQL only needs the provider; the unresolvable host proves that no server is contacted.
		using var context = new MigrationsContextFactory().CreateDbContext(["--ConnectionStrings:NpgsqlConnection=Host=postgres.invalid;Database=tests"]);
		var migrator = context.GetService<IMigrator>();

		var up = migrator.GenerateScript();
		var down = migrator.GenerateScript(context.Database.GetMigrations().Last(), Migration.InitialDatabase);

		Assert.Contains("CREATE TABLE dbo.users", up);
		Assert.Contains("ix_users_username", up);
		Assert.Contains("DROP TABLE dbo.users", down);
	}
}
