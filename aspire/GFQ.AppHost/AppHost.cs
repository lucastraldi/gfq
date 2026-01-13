using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
                      .WithDataBindMount("./postgres-data")
                      .AddDatabase("gfq-db");

var api = builder.AddProject<Projects.GFQ_WebAPI>("gfq-api")
    .WithReference(postgres);

builder.AddViteApp("gfq-app", "../../src/GFQ.Client")
    .WithReference(api)
    .WithEnvironment("VITE_API_URL", api.GetEndpoint("https"))
    .WithExternalHttpEndpoints();

builder.Build().Run();
