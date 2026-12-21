using Aspire.PostgreSQLSample.Core.ApplicationServices;
using Aspire.PostgreSQLSample.Core.Enums;
using Aspire.PostgreSQLSample.Core.Models;

using NSubstitute;

namespace Aspire.PostgreSQLSample.Core.UnitTest.ApplicationServices;

public class UserServicesUnitTest
{
	private static readonly DateTimeOffset Now = new(2024, 9, 21, 18, 29, 9, TimeSpan.Zero);

	private readonly IUserRepository _repository = Substitute.For<IUserRepository>();

	[Fact]
	public async Task UserAddService_HashesPasswordAndStoresLowercaseUsername()
	{
		var generator = Substitute.For<IUserIdGenerator>();
		generator.NewId().Returns("newid");
		var hasher = Substitute.For<IPasswordHasher>();
		hasher.HashPassword("P@ssw0rd").Returns("hashed");

		var actual = await new UserAddService(generator, hasher, _repository)
			.Handle(new UserAddRequest("Gordon_Hung", "P@ssw0rd"), CancellationToken.None);

		Assert.Equal("newid", actual);
		await _repository.Received(1).AddAsync("newid", "gordon_hung", "hashed", Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task UserGetByIdService_WhenFound_MapsResponse()
	{
		_repository.GetByIdAsync("abc", Arg.Any<CancellationToken>())
			.Returns(new UserInfo("abc", "gordon", "hashed", UserState.Enable, Now, Now));

		var actual = await new UserGetByIdService(_repository).Handle(new UserGetByIdRequest("ABC"), CancellationToken.None);

		Assert.Equal(new UserInfoResponse("abc", "gordon", UserState.Enable, Now, Now), actual);
	}

	[Fact]
	public async Task UserGetByIdService_WhenMissing_ReturnsNull()
	{
		_repository.GetByIdAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		Assert.Null(await new UserGetByIdService(_repository).Handle(new UserGetByIdRequest("missing"), CancellationToken.None));
	}

	[Fact]
	public async Task UserGetByUsernameService_WhenFound_MapsResponse()
	{
		_repository.GetByUsernameAsync("gordon_hung", Arg.Any<CancellationToken>())
			.Returns(new UserInfo("abc", "gordon_hung", "hashed", UserState.Disable, Now, Now));

		var actual = await new UserGetByUsernameService(_repository).Handle(new UserGetByUsernameRequest("Gordon_Hung"), CancellationToken.None);

		Assert.Equal(new UserInfoResponse("abc", "gordon_hung", UserState.Disable, Now, Now), actual);
	}

	[Fact]
	public async Task UserGetByUsernameService_WhenMissing_ReturnsNull()
	{
		_repository.GetByUsernameAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns((UserInfo?)null);

		Assert.Null(await new UserGetByUsernameService(_repository).Handle(new UserGetByUsernameRequest("nobody"), CancellationToken.None));
	}
}
