using System.Reflection;
using Mediator;
using Microsoft.Extensions.DependencyInjection.Extensions;

// ReSharper disable once CheckNamespace
namespace Microsoft.Extensions.DependencyInjection;

public static class ServiceCollectionExtensions
{
    extension(IServiceCollection services)
    {
        public IServiceCollection AddMediator(Action<IMediatorConfig> config)
        {
            services.TryAddScoped<IMediator, Mediator.Mediator>();
            var mediatorConfig = new MediatorConfig();
            config(mediatorConfig);
            mediatorConfig.Register(services);
            return services;
        }
    }
}

public interface IMediatorConfig
{
    IMediatorConfig AddHandlersFromAssembly(Assembly assembly);
    IMediatorConfig AddHandlersFromAssemblies(IEnumerable<Assembly> assemblies);
    IMediatorConfig AddHandler(Type handlerType);
    IMediatorConfig ConfigureRequestBehaviors(Action<IBehaviorConfigBuilder> configure);
    IMediatorConfig ConfigureNotificationBehaviors(Action<IBehaviorConfigBuilder> configure);
}

public interface IBehaviorConfigBuilder
{
    IBehaviorConfigBuilder AddBehavior(Type behaviorType);
}

file sealed class MediatorConfig : IMediatorConfig
{
    // RequestHandlerImplementation<TRequest, TResult> : IRequestHandler<TRequest, TResult> where TRequest : IRequest<TResult>
    private readonly HashSet<Type> _requestHandlerTypes = [];
    // NotificationHandlerImplementation<TNotification> : INotificationHandler<TNotification>
    private readonly HashSet<Type> _notificationHandlerTypes = [];
    private readonly List<Type> _requestBehaviorTypes = [];
    private readonly List<Type> _notificationBehaviorTypes = [];

    public IMediatorConfig AddHandlersFromAssembly(Assembly assembly)
    {
        var candidateTypes = assembly.GetTypes()
            .Where(t => t is { IsGenericType: false, IsAbstract: false, IsInterface: false, IsValueType: false });

        foreach (var candidateType in candidateTypes)
        {
            InternalAddHandler(candidateType);
        }
        
        return this;
    }

    public IMediatorConfig AddHandlersFromAssemblies(IEnumerable<Assembly> assemblies)
    {
        foreach (var assembly in assemblies)
        {
            AddHandlersFromAssembly(assembly);
        }

        return this;
    }

    public IMediatorConfig AddHandler(Type handlerType)
    {
        if (handlerType.IsGenericType)
        {
            throw new ArgumentException(paramName: nameof(handlerType), message: "Handlers cannot be generic.");
        }

        if (handlerType.IsInterface)
        {
            throw new ArgumentException(paramName: nameof(handlerType), message: "Handlers cannot be interfaces.");
        }

        if (handlerType.IsAbstract)
        {
            throw new ArgumentException(paramName: nameof(handlerType), message: "Handlers cannot be abstract.");
        }

        if (handlerType.IsValueType)
        {
            throw new ArgumentException(paramName: nameof(handlerType), message: "Handlers cannot be value types.");
        }

        InternalAddHandler(handlerType);
        return this;
    }

    public IMediatorConfig ConfigureRequestBehaviors(Action<IBehaviorConfigBuilder> configure)
    {
        var behaviorConfig = new BehaviorConfig();
        configure(behaviorConfig);

        _requestBehaviorTypes.AddRange(behaviorConfig.Build());

        return this;
    }

    public IMediatorConfig ConfigureNotificationBehaviors(Action<IBehaviorConfigBuilder> configure)
    {
        var behaviorConfig = new BehaviorConfig();
        configure(behaviorConfig);
        
        _notificationBehaviorTypes.AddRange(behaviorConfig.Build());
        return this;
    }

    internal void Register(IServiceCollection services)
    {
        // Register request handlers
        foreach (var handlerType in _requestHandlerTypes)
        {
            // Register THandler as self so it can be resolved in the pipeline using GetRequiredService<THandler>()
            services.AddScoped(handlerType);


            // Allow one class to define multiple handlers
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>));

            foreach (var handlerInterface in handlerInterfaces)
            {
                var typeArgs = handlerInterface.GetGenericArguments();
                var register = _registerRequestHandlerMethod.MakeGenericMethod([.. typeArgs, handlerType]);
                register.Invoke(null, [services]);
            }
        }

        foreach (var handlerType in _notificationHandlerTypes)
        {
            // Allow one class to define multiple handlers
            var handlerInterfaces = handlerType.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(INotificationHandler<>));

            foreach (var handlerInterface in handlerInterfaces)
            {
                var typeArgs = handlerInterface.GetGenericArguments();
                var serviceType = typeof(INotificationHandler<>).MakeGenericType(typeArgs);
                services.AddScoped(serviceType, handlerType);
            }
        }

        foreach (var requestBehaviorType in _requestBehaviorTypes)
        {
            services.AddScoped(requestBehaviorType);
        }

        foreach (var notificationBehaviorType in _notificationBehaviorTypes)
        {
            services.AddScoped(notificationBehaviorType);
        }

        services.AddSingleton(
            new BehaviorOptions
            {
                RequestBehaviorTypes = _requestBehaviorTypes.ToArray(),
                NotificationBehaviorTypes = _notificationBehaviorTypes.ToArray(),
            }
        );
    }

    private readonly MethodInfo _registerRequestHandlerMethod = typeof(MediatorConfig)
        .GetMethod(nameof(RegisterRequestHandler), BindingFlags.NonPublic | BindingFlags.Static)!;

    private static void RegisterRequestHandler<TRequest, TResult, THandler>(IServiceCollection services)
        where THandler : IRequestHandler<TRequest, TResult> 
        where TRequest : IRequest<TResult>
    {
        services.AddTransient<IRequestHandler<TRequest, TResult>, RequestPipeline<TRequest, TResult, THandler>>();
    }


    private void InternalAddHandler(Type candidateType)
    {
        var interfaces = candidateType.GetInterfaces();

        foreach (var i in interfaces)
        {
            if(!i.IsGenericType) continue;

            var t = i.GetGenericTypeDefinition();

            if (t == typeof(IRequestHandler<,>))
            {
                _requestHandlerTypes.Add(candidateType);
            }
            else if (t == typeof(INotificationHandler<>))
            {
                _notificationHandlerTypes.Add(candidateType);
            }
        }
    }
}

file sealed class BehaviorOptions
{
    public required Type[] RequestBehaviorTypes { get; init; }
    public required Type[] NotificationBehaviorTypes { get; init; }
}

file sealed class BehaviorConfig : IBehaviorConfigBuilder
{
    private readonly List<Type> _behaviorTypes = [];

    public IBehaviorConfigBuilder AddBehavior(Type behaviorType)
    {
        _behaviorTypes.Add(behaviorType);
        return this;
    }

    public List<Type> Build()
        => _behaviorTypes;
}

file sealed class RequestPipeline<TRequest, TResult, THandler>(
        IServiceProvider provider,
        THandler handler,
        BehaviorOptions options
    ) : IRequestHandler<TRequest, TResult>
    where TRequest : IRequest<TResult>
    where THandler : IRequestHandler<TRequest, TResult>
{

    private readonly Type[] _behaviors = options.RequestBehaviorTypes;
    private int _index;
    public async ValueTask<TResult> Handle(TRequest request, CancellationToken ct)
    {
        _index = 0;
        return await Next(request, ct);
    }

    private async ValueTask<TResult> Next(TRequest request, CancellationToken ct)
    {
        if (_index < _behaviors.Length)
        {
            return await InvokeBehavior(request, ct);
        }

        return await handler.Handle(request, ct);

    }

    private async ValueTask<TResult> InvokeBehavior(TRequest request, CancellationToken ct)
    {
        var behaviorType = _behaviors[_index++];
        behaviorType = behaviorType.MakeGenericType(typeof(TRequest), typeof(TResult));
        var behavior = (IRequestBehavior<TRequest, TResult>)provider.GetRequiredService(behaviorType);
        return await behavior.Handle(request, Next, ct);
    }
}

file sealed class NotificationPipeline<T>(IServiceProvider provider, IEnumerable<INotificationHandler<T>> handlers, BehaviorOptions options) : INotificationHandler<T>
{
    private readonly Type[] _behaviors = options.NotificationBehaviorTypes;
    private int _index;

    public async Task Handle(T notification, CancellationToken ct)
    {
        _index = 0;
        await Next(notification, ct);
    }

    public Task Next(T notification, CancellationToken ct)
    {
        if (_index < _behaviors.Length)
        {
            return InvokeBehavior(notification, ct);
        }

        return InvokeHandlers(notification, ct);

    }

    private Task InvokeHandlers(T notification, CancellationToken ct)
    {
        return Task.WhenAll(
            handlers.Select(h => h.Handle(notification, ct))
        );
    }

    private Task InvokeBehavior(T notification, CancellationToken ct)
    {
        var behaviorType = _behaviors[_index++];
        behaviorType = behaviorType.MakeGenericType(typeof(T));
        var behavior = (INotificationBehavior<T>)provider.GetRequiredService(behaviorType);
        return behavior.Handle(notification, Next, ct);
    }
}
