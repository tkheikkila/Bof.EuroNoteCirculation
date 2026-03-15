using App.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace App;

public static class MediatRServiceConfigurationExtensions
{
    public static MediatRServiceConfiguration RegisterAppServices(this MediatRServiceConfiguration cfg)
    {
        return cfg.RegisterServicesFromAssemblyContaining<QueryCurrentExchangeRates.Request>();
    }
}