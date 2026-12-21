using Aspire.PostgreSQLSample.Core.ApplicationServices;

using MediatR;

using Microsoft.Extensions.DependencyInjection;

namespace Aspire.PostgreSQLSample.Core.UnitTest.DependencyInjection;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddPostgreSQLSampleCore_RegistersMediatorAndHandlers()
	{
		var services = new ServiceCollection().AddPostgreSQLSampleCore();

		Assert.Contains(services, d => d.ServiceType == typeof(IMediator));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserAddRequest, string>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByIdRequest, UserInfoResponse?>));
		Assert.Contains(services, d => d.ServiceType == typeof(IRequestHandler<UserGetByUsernameRequest, UserInfoResponse?>));
	}
}
