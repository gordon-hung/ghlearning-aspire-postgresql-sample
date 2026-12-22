using System.Net.Http.Json;
using System.Runtime.CompilerServices;

using Aspire.PostgreSQLSample.Core;
using Aspire.PostgreSQLSample.Core.Enums;
using Aspire.PostgreSQLSample.Core.Models;
using Aspire.PostgreSQLSample.RESTful.ViewModels;
using Aspire.PostgreSQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.Extensions.DependencyInjection;

using NSubstitute;

namespace Aspire.PostgreSQLSample.RESTful.UnitTest;

public class StartupTests
{
	private readonly IUserRepository _repository = Substitute.For<IUserRepository>();

	[Fact]
	public async Task Alive_ReturnsHealthy()
	{
		await using var factory = CreateFactory();
		using var client = factory.CreateClient();

		Assert.Equal("Healthy", await client.GetStringAsync("/alive"));
	}

	[Fact]
	public async Task Swagger_DescribesTheEndpoints()
	{
		await using var factory = CreateFactory();
		using var client = factory.CreateClient();

		Assert.Contains("\"/api/Users\"", await client.GetStringAsync("/swagger/v1/swagger.json"));
	}

	[Fact]
	public async Task Startup_MigratesAndSeedsTheDefaultUser()
	{
		RecordingMigrator.MigrateCalls.Value = new StrongBox<int>();
		await using var factory = CreateFactory();
		using var client = factory.CreateClient();

		Assert.Equal(1, RecordingMigrator.MigrateCalls.Value.Value);
		await _repository.Received(1).AddAsync(
			Arg.Any<string>(),
			"gordon_hung",
			Arg.Is<string>(x => !string.IsNullOrEmpty(x)),
			Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task GetUserById_ReturnsTheStoredUser()
	{
		var createdAt = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
		_repository.GetByIdAsync("user-id", Arg.Any<CancellationToken>())
			.Returns(new UserInfo("user-id", "someone", "hash", UserState.Enable, createdAt, createdAt.AddDays(1)));
		await using var factory = CreateFactory();
		using var client = factory.CreateClient();

		var user = await client.GetFromJsonAsync<UserInfoViewModel>("/api/users/user-id/id");

		Assert.Equal(new UserInfoViewModel("user-id", "someone", UserState.Enable, createdAt, createdAt.AddDays(1)), user);
	}

	private IsolatedAppFactory CreateFactory() => new(services => services
		.ConfigureDbContext<PostgresContext>(options => options.ReplaceService<IMigrator, RecordingMigrator>())
		.AddSingleton(_repository));

	/// <summary>
	/// Records Database.Migrate() instead of opening a connection.
	/// </summary>
	private sealed class RecordingMigrator : IMigrator
	{
		public static AsyncLocal<StrongBox<int>?> MigrateCalls { get; } = new();

		public void Migrate(string? targetMigration)
		{
			if (MigrateCalls.Value is { } calls)
			{
				calls.Value++;
			}
		}

		public Task MigrateAsync(string? targetMigration, CancellationToken cancellationToken = default)
			=> throw new NotSupportedException();

		public string GenerateScript(string? fromMigration = null, string? toMigration = null, MigrationsSqlGenerationOptions options = MigrationsSqlGenerationOptions.Default)
			=> throw new NotSupportedException();

		public bool HasPendingModelChanges() => throw new NotSupportedException();
	}
}
