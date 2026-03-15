using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Mediator.Tests;

public class TestRequestWithBehavior : IRequest<string>;

public class TestRequestHandlerWithBehavior : IRequestHandler<TestRequestWithBehavior, string>
{
    public static bool Called { get; set; }

    public ValueTask<string> Handle(TestRequestWithBehavior request, CancellationToken ct)
    {
        Called = true;
        return ValueTask.FromResult<string>("Handler Result");
    }
}

public static class Called
{
    public static List<Type> Behaviors { get; set; } = [];
}

public class TestBehavior<TRequest, TResult> : IRequestBehavior<TRequest, TResult>
    where TRequest : IRequest<TResult>
{
    public async ValueTask<TResult> Handle(
        TRequest request,
        Func<TRequest, CancellationToken, ValueTask<TResult>> next,
        CancellationToken ct)
    {
        Called.Behaviors.Add(typeof(TestBehavior<TRequest, TResult>));
        var result = await next(request, ct);

        return result;
    }
}

public class BehaviorExecutionTests
{
    [Fact]
    public async Task WithBehaviors_BehaviorIsExecuted()
    {
        // Arrange
        var services = new ServiceCollection();

        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestRequestHandlerWithBehavior));
            config.ConfigureRequestBehaviors(behaviorConfig =>
            {
                behaviorConfig.AddBehavior(typeof(TestBehavior<,>));
            });
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        _ = await mediator.Send<string>(new TestRequestWithBehavior(), CancellationToken.None);

        // Assert
        TestRequestHandlerWithBehavior.Called.ShouldBeTrue();
    }

    [Fact]
    public async Task Send_ExecutesRequestHandler()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestRequestHandlerWithBehavior));
            config.ConfigureRequestBehaviors(behaviorConfig =>
            {
                behaviorConfig.AddBehavior(typeof(TestBehavior<,>)); 
            });
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        _ = await mediator.Send(new TestRequestWithBehavior(), CancellationToken.None);

        // Assert
        Called.Behaviors.ShouldNotBeEmpty();
        Called.Behaviors.ShouldContain(typeof(TestBehavior<TestRequestWithBehavior, string>));
    }
}
