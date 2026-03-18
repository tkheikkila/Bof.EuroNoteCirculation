using Microsoft.Extensions.Configuration;

var builder = DistributedApplication.CreateBuilder(args);
// Let developers store sensitive configuration values in user secrets during development, without having to worry about accidentally committing them to source control.
builder.Configuration.AddUserSecrets<Program>();

builder.AddAzureContainerAppEnvironment("bof-env");

var apiService = builder.AddProject<Projects.Api>("api")
    .WithHttpHealthCheck("/health")
    .WithExternalHttpEndpoints()
    .PublishAsAzureContainerApp((infra, app) =>
    {
        app.Configuration.Ingress.External = true;
        app.Configuration.Ingress.AllowInsecure = true;
    });

if (builder.ExecutionContext.IsPublishMode)
{
    // In publish mode, we want to build a Docker image for the frontend app and deploy it as an Azure Container App.
    IResourceBuilder<IResourceWithEndpoints> frontend = builder
        .AddDockerfile("frontend", "../../frontend")
        .WithReference(apiService)
        // Vite only accepts environment variables prefixed with VITE_, so we need to map the API service endpoints to those variables
        .WithEnvironment("VITE_API_BASE_URL_HTTP", apiService.GetEndpoint("http"))
        .WithEnvironment("VITE_API_BASE_URL_HTTPS", apiService.GetEndpoint("https"))
        .WithHttpEndpoint(targetPort: 80, name: "http")
        .WithExternalHttpEndpoints()
        .PublishAsAzureContainerApp((infra, app) =>
        {
            app.Configuration.Ingress.External = true;
            app.Configuration.Ingress.AllowInsecure = true;
            app.Configuration.Ingress.TargetPort = 80;
        });
}
else
{
    // During development, we want to run the frontend app using Vite's development server, which provides features like hot module replacement for a better developer experience.
    IResourceBuilder<IResourceWithEndpoints> frontend = builder
        .AddViteApp("frontend", "../../frontend")
        .WithNpm()
        .WithReference(apiService)
        // Vite only accepts environment variables prefixed with VITE_, so we need to map the API service endpoints to those variables
        .WithEnvironment("VITE_API_BASE_URL_HTTP", apiService.GetEndpoint("http"))
        .WithEnvironment("VITE_API_BASE_URL_HTTPS", apiService.GetEndpoint("https"))
        // Override the existing http endpoint created by AddViteApp.
        // This makes it easier for developers to access the frontend app at http://localhost:8080 without having to worry about the port number changing every time the app is restarted.
        .WithEndpoint("http", endpoint => endpoint.Port = builder.Configuration.GetValue("Development:Frontend:Port", 8080))
        .WithExternalHttpEndpoints();
}

builder.Build().Run();
