using Microsoft.Extensions.DependencyInjection;

namespace Bof.OpenData;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddBofOpenDataClient()
        {
            return services.AddBofOpenDataClient<BofOpenDataClient>();
        }

        // For testing, we can inject a mock client by specifying the type parameter T.
        public IServiceCollection AddBofOpenDataClient<T>()
            where T : class, IBofOpenDataClient
        {
            services
                .AddSingleton<IBofOpenDataClient, T>()
                .AddHttpClient<T>();
            return services;
        }
    }
}