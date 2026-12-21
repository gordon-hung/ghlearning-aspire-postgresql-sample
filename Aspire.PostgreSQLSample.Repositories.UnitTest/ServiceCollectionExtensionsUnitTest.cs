using Aspire.PostgreSQLSample.Core;

using Microsoft.Extensions.DependencyInjection;

namespace Aspire.PostgreSQLSample.Repositories.UnitTest;

public class ServiceCollectionExtensionsUnitTest
{
	[Fact]
	public void AddPostgreSQLSampleRepository_RegistersRepositoryServices()
	{
		var services = new ServiceCollection().AddPostgreSQLSampleRepository();

		Assert.Contains(services, d => d.ServiceType == typeof(TimeProvider) && d.Lifetime == ServiceLifetime.Singleton);
		Assert.Contains(services, d => d.ServiceType == typeof(IUserIdGenerator) && d.ImplementationType == typeof(UserIdGenerator));
		Assert.Contains(services, d => d.ServiceType == typeof(IPasswordHasher) && d.ImplementationType == typeof(PasswordHasher));
		Assert.Contains(services, d => d.ServiceType == typeof(IUserRepository) && d.ImplementationType == typeof(UserRepository));
	}
}
