var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var apiService = builder.AddProject<Projects.Api>("api")
    .WithHttpHealthCheck("/health");
    //.WithEnvironment("AllowedOrigins__0", "https://localhost:9876");

var frontend = builder
    .AddViteApp("frontend", "../../frontend")
    .WithReference(apiService)
    .WaitFor(apiService)
    // Vite only accepts environment variables prefixed with VITE_, so we need to map the API service endpoints to those variables
    .WithEnvironment("VITE_API_BASE_URL_HTTP", apiService.GetEndpoint("http"))
    .WithEnvironment("VITE_API_BASE_URL_HTTPS", apiService.GetEndpoint("https"));
    //.WithEnvironment("PORT", "9876"); // Vite uses the PORT environment variable to determine which port to listen on. Make it a constant so we can force CORS to work.

builder.Build().Run();
