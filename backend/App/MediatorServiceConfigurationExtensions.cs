using App.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace App;

public static class MediatorServiceConfigurationExtensions
{
    public static IMediatorConfig RegisterAppServices(this IMediatorConfig cfg)
    {
        return cfg.AddHandlersFromAssembly(typeof(QueryCurrentExchangeRates.Request).Assembly);
    }
}