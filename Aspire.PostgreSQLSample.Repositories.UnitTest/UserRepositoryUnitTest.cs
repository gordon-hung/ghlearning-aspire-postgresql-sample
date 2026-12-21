using Aspire.PostgreSQLSample.Core.Enums;
using Aspire.PostgreSQLSample.MigrationEntry.Entities;

using Microsoft.EntityFrameworkCore;

using NSubstitute;

namespace Aspire.PostgreSQLSample.Repositories.UnitTest;

public sealed class UserRepositoryUnitTest : IDisposable
{
	private static readonly DateTimeOffset Now = new(2024, 9, 21, 18, 29, 9, TimeSpan.Zero);

	private readonly PostgresContext _context = new(new DbContextOptionsBuilder<PostgresContext>()
		.UseInMemoryDatabase($"users-{Guid.NewGuid():N}")
		.Options);

	private readonly UserRepository _sut;

	public UserRepositoryUnitTest()
	{
		var timeProvider = Substitute.For<TimeProvider>();
		timeProvider.GetUtcNow().Returns(Now);
		_sut = new UserRepository(_context, timeProvider);
	}

	public void Dispose() => _context.Dispose();

	[Fact]
	public async Task AddAsync_StoresEnabledUserWithCurrentTime()
	{
		await _sut.AddAsync("id1", "gordon", "hashed");

		var actual = await _context.Users.SingleAsync(u => u.Id == "id1");
		Assert.Equal("gordon", actual.Username);
		Assert.Equal("hashed", actual.Password);
		Assert.Equal((int)UserState.Enable, actual.State);
		Assert.Equal(Now.UtcDateTime, actual.CreatedAt);
		Assert.Equal(Now.UtcDateTime, actual.UpdateAt);
	}

	[Fact]
	public async Task AddAsync_WhenIdAlreadyExists_Throws()
	{
		await _sut.AddAsync("id1", "gordon", "hashed");

		await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.AddAsync("id1", "other", "hashed").AsTask());
	}

	[Fact]
	public async Task GetByIdAsync_ReturnsUserOrNull()
	{
		await _sut.AddAsync("id1", "gordon", "hashed");

		var actual = await _sut.GetByIdAsync("id1");

		Assert.NotNull(actual);
		Assert.Equal("gordon", actual.Username);
		Assert.Equal(UserState.Enable, actual.State);
		Assert.Null(await _sut.GetByIdAsync("missing"));
	}

	[Fact]
	public async Task GetByUsernameAsync_ReturnsUserOrNull()
	{
		await _sut.AddAsync("id1", "gordon", "hashed");

		var actual = await _sut.GetByUsernameAsync("gordon");

		Assert.NotNull(actual);
		Assert.Equal("id1", actual.Id);
		Assert.Null(await _sut.GetByUsernameAsync("nobody"));
	}

	[Fact]
	public async Task UpdatePasswordAsync_ChangesPassword()
	{
		await _sut.AddAsync("id1", "gordon", "old");

		await _sut.UpdatePasswordAsync("id1", "new");

		Assert.Equal("new", (await _context.Users.SingleAsync(u => u.Id == "id1")).Password);
	}

	[Fact]
	public async Task UpdatePasswordAsync_WhenUserMissing_Throws()
		=> await Assert.ThrowsAsync<InvalidOperationException>(() => _sut.UpdatePasswordAsync("missing", "new").AsTask());
}
