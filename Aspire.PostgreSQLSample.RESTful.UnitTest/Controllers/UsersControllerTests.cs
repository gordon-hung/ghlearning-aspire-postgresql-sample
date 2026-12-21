using Aspire.PostgreSQLSample.Core;
using Aspire.PostgreSQLSample.Core.ApplicationServices;
using Aspire.PostgreSQLSample.Core.Enums;
using Aspire.PostgreSQLSample.RESTful.Controllers;
using Aspire.PostgreSQLSample.RESTful.ViewModels;

using MediatR;

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

using NSubstitute;

namespace Aspire.PostgreSQLSample.RESTful.UnitTest.Controllers;

public class UsersControllerTests
{
	private static readonly DateTimeOffset Now = new(2024, 1, 1, 0, 0, 0, TimeSpan.Zero);

	private readonly IMediator _mediator = Substitute.For<IMediator>();

	private static UsersController CreateSut() => new()
	{
		ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() }
	};

	[Fact]
	public async Task NewId_ReturnsGeneratedId()
	{
		var generator = Substitute.For<IUserIdGenerator>();
		generator.NewId().Returns("abc123");

		Assert.Equal("abc123", await CreateSut().NewId(generator));
	}

	[Fact]
	public async Task UserAddAsync_SendsUserAddRequest()
	{
		_mediator.Send(Arg.Any<UserAddRequest>(), Arg.Any<CancellationToken>()).Returns("new-id");

		var actual = await CreateSut().UserAddAsync(_mediator, new UserAddViewModel { UserName = "gordon", Password = "P@ssw0rd" });

		Assert.Equal("new-id", actual);
		await _mediator.Received(1).Send(new UserAddRequest("gordon", "P@ssw0rd"), Arg.Any<CancellationToken>());
	}

	[Fact]
	public async Task UserGetByIdAsync_WhenFound_ReturnsViewModel()
	{
		_mediator.Send(new UserGetByIdRequest("id1"), Arg.Any<CancellationToken>())
			.Returns(new UserInfoResponse("id1", "gordon", UserState.Enable, Now, Now));

		var actual = await CreateSut().UserGetByIdAsync(_mediator, "id1");

		Assert.Equal(new UserInfoViewModel("id1", "gordon", UserState.Enable, Now, Now), actual);
	}

	[Fact]
	public async Task UserGetByIdAsync_WhenMissing_ReturnsNull()
	{
		_mediator.Send(Arg.Any<UserGetByIdRequest>(), Arg.Any<CancellationToken>()).Returns((UserInfoResponse?)null);

		Assert.Null(await CreateSut().UserGetByIdAsync(_mediator, "missing"));
	}

	[Fact]
	public async Task UserGetByUsernameAsync_WhenFound_ReturnsViewModel()
	{
		_mediator.Send(new UserGetByUsernameRequest("gordon"), Arg.Any<CancellationToken>())
			.Returns(new UserInfoResponse("id1", "gordon", UserState.Disable, Now, Now));

		var actual = await CreateSut().UserGetByUsernameAsync(_mediator, "gordon");

		Assert.Equal(new UserInfoViewModel("id1", "gordon", UserState.Disable, Now, Now), actual);
	}

	[Fact]
	public async Task UserGetByUsernameAsync_WhenMissing_ReturnsNull()
	{
		_mediator.Send(Arg.Any<UserGetByUsernameRequest>(), Arg.Any<CancellationToken>()).Returns((UserInfoResponse?)null);

		Assert.Null(await CreateSut().UserGetByUsernameAsync(_mediator, "nobody"));
	}
}
