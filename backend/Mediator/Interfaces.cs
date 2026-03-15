namespace Mediator;

/// <summary>
/// MediatR is a great library, but unfortunately licensed.
/// I've ported this simple implementation of the mediator pattern from a personal project
/// in an effort to avoid adding a paid dependency and to have more control over the implementation details.
/// </summary>
public interface IMediator
{
    ValueTask<TResult> Send<TResult>(IRequest<TResult> request, CancellationToken ct);
    ValueTask Notify(object notification, CancellationToken ct);
}

public interface IRequest<TResult>;

public interface IRequestHandler<in TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    ValueTask<TResult> Handle(TRequest request, CancellationToken ct);
}

public interface IRequestBehavior<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    ValueTask<TResult> Handle(TRequest request, Func<TRequest, CancellationToken, ValueTask<TResult>> next, CancellationToken ct);
}

public interface INotificationHandler<in TNotification>
{
    Task Handle(TNotification notification, CancellationToken ct);
}

public interface INotificationBehavior<TNotification>
{
    Task Handle(TNotification notification, Func<TNotification, CancellationToken, Task> next, CancellationToken ct);
}