var builder = DistributedApplication.CreateBuilder(args);

builder.AddDockerComposeEnvironment("docker");

var postgres = builder.AddPostgres("postgres")
                      .WithLifetime(ContainerLifetime.Persistent)
                      .WithDataVolume();

var db = postgres.AddDatabase("db");

var cache = builder.AddRedis("cache")
                   .WithLifetime(ContainerLifetime.Persistent)
                   .WithDataVolume();

var seeder = builder.AddProject<Projects.Seeder>("seeder")
                    .WithReference(db)
                    .WaitFor(db);

var api = builder.AddProject<Projects.WebApi>("api")
                 .WithReference(db)
                 .WithReference(cache)
                 .WaitFor(cache)
                 .WithReference(seeder)
                 .WaitForCompletion(seeder)
                 .WithUrlForEndpoint("https", static url => url.DisplayText = "https")
                 .WithUrlForEndpoint("http", static url => url.DisplayText = "http")
                 .WithUrlForEndpoint("https", static _ => new()
                 {
                     Url = "/openapi/v1.json",
                     DisplayText = "openapi"
                 })
                 .WithHttpHealthCheck("/alive", endpointName: "https")
                 .PublishAsDockerFile(b => b.WithDockerfile("../..", "./src/WebApi/Dockerfile"));

builder.AddExecutable("kiota", "kiota", "..")
       .WithReference(api)
       .WaitFor(api)
       .WithArgs("generate",
                 "--language",
                 "csharp",
                 "--openapi",
                 ReferenceExpression.Create($"{api.GetEndpoint("https").Property(EndpointProperty.Url)}/openapi/v1.json"),
                 "--namespace-name",
                 "VictorFrye.SecretSanta.Sdk",
                 "--class-name",
                 "SantaApiClient",
                 "--output",
                 "./Sdk",
                 "--additional-data",
                 "false")
       .WithExplicitStart();

await builder.Build().RunAsync();
