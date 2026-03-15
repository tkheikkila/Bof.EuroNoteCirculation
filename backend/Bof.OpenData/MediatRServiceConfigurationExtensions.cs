using Bof.OpenData.TimeSeries.V4;
using Microsoft.Extensions.DependencyInjection;

namespace Bof.OpenData;

public static class MediatRServiceConfigurationExtensions
{
    public static MediatRServiceConfiguration RegisterBofOpenDataServices(this MediatRServiceConfiguration cfg)
    {
        return cfg.RegisterServicesFromAssemblyContaining<GetObservations.Request>();
    }
}
