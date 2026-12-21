using Aspire.PostgreSQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;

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
}
