using Bof.OpenData.TimeSeries.V4;
using Microsoft.Extensions.DependencyInjection;

namespace Bof.OpenData;

public static class MediatorServiceConfigurationExtensions
{
    public static IMediatorConfig RegisterBofOpenDataServices(this IMediatorConfig cfg)
    {
        return cfg.AddHandlersFromAssembly(typeof(GetObservations.Request).Assembly);
    }
}
