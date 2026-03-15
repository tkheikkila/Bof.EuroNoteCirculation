using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);
// Let developers store sensitive configuration values in user secrets during development, without having to worry about accidentally committing them to source control.
builder.Configuration.AddUserSecrets<Program>();

var apiService = builder.AddProject<Projects.Api>("api")
    .WithHttpHealthCheck("/health");

var frontend = builder
    .AddViteApp("frontend", "../../frontend")
    .WithReference(apiService)
    .WaitFor(apiService)
    // Vite only accepts environment variables prefixed with VITE_, so we need to map the API service endpoints to those variables
    .WithEnvironment("VITE_API_BASE_URL_HTTP", apiService.GetEndpoint("http"))
    .WithEnvironment("VITE_API_BASE_URL_HTTPS", apiService.GetEndpoint("https"))
    // Override the existing http endpoint created by AddViteApp.
    // This makes it easier for developers to access the frontend app at http://localhost:8080 without having to worry about the port number changing every time the app is restarted.
    .WithEndpoint("http", endpoint => endpoint.Port = builder.Configuration.GetValue("Development:Frontend:Port", 8080))
    .WithExternalHttpEndpoints();

builder.Build().Run();
