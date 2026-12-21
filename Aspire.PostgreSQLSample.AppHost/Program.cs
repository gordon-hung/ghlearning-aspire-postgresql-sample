using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var username = builder.AddParameter("username", secret: true);
var password = builder.AddParameter("password", secret: true);

var postgres = builder.AddPostgres("postgresdb", username, password).WithPgAdmin();
var postgresdb = postgres.AddDatabase("NpgsqlConnection");

builder.AddDotnetProject("aspire-postgresqlsample-restful", "../Aspire.PostgreSQLSample.RESTful/Aspire.PostgreSQLSample.RESTful.csproj")
	.WithReference(postgresdb)
	.WaitFor(postgresdb);

builder.Build().Run();
