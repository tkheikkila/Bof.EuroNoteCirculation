using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace Mediator;

internal sealed class Mediator(
    IServiceProvider provider
) : IMediator
{
    private readonly MethodInfo _handleRequestMethod = typeof(Mediator).GetMethod(nameof(HandleRequest), BindingFlags.Instance | BindingFlags.NonPublic)!;
    private readonly MethodInfo _handleNotificationMethod = typeof(Mediator).GetMethod(nameof(HandleNotification), BindingFlags.Instance | BindingFlags.NonPublic)!;

    public async ValueTask<TResult> Send<TResult>(IRequest<TResult> request, CancellationToken ct)
    {
        // HandleRequest<_> => HandleRequest<SomeRequest> where SomeRequest : IRequest<TResult>
        var method = _handleRequestMethod.MakeGenericMethod(request.GetType(), typeof(TResult));
        var result = await (ValueTask<TResult>)method.Invoke(this, [request, ct])!;

        return result;
    }

    public async ValueTask Notify(object notification, CancellationToken ct)
    {
        // HandleNotification<_> => HandleNotification<SomeNotification>
        var method = _handleNotificationMethod.MakeGenericMethod(notification.GetType());
        await (ValueTask)method.Invoke(this, [notification, ct])!;
    }

    private ValueTask<TResult> HandleRequest<TRequest, TResult>(TRequest request, CancellationToken ct)
        where TRequest : IRequest<TResult>
    {
        var handler = provider.GetRequiredService<IRequestHandler<TRequest, TResult>>();
        return handler.Handle(request, ct);
    }

    private async ValueTask HandleNotification<TNotification>(TNotification notification, CancellationToken ct)
    {
        var handlers = provider.GetServices<INotificationHandler<TNotification>>().ToArray();

        if (handlers.Length > 0)
        {
            await Task.WhenAll(
                handlers.Select(handler => handler.Handle(notification, ct))
            );
        }
    }
}
