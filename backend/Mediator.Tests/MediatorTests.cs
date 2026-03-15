using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Mediator.Tests;

public class TestRequest : IRequest<string>;

public class TestRequestHandler : IRequestHandler<TestRequest, string>
{
    public ValueTask<string> Handle(TestRequest request, CancellationToken ct)
    {
        return ValueTask.FromResult("Success");
    }
}

public class TestNotification;

public class TestNotificationHandler : INotificationHandler<TestNotification>
{
    public bool WasCalled { get; private set; }
    public Task Handle(TestNotification notification, CancellationToken ct)
    {
        WasCalled = true;
        return Task.CompletedTask;
    }
}

public class MediatorTests
{
    [Fact]
    public async Task Send_WithValidRequest_ReturnsSuccessResult()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestRequestHandler));
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send<string>(new TestRequest(), CancellationToken.None);

        // Assert
        result.ShouldBe("Success");
    }

    [Fact]
    public async Task Notify_WithRegisteredHandler_CallsHandler()
    {
        // Arrange
        var services = new ServiceCollection();
        var handler = new TestNotificationHandler();
        services.AddSingleton<INotificationHandler<TestNotification>>(handler);
        services.AddMediator(config =>
        {
            //config.AddHandler(typeof(TestNotificationHandler));
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Notify(new TestNotification(), CancellationToken.None);

        // Assert
        handler.WasCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task Notify_WithMultipleHandlers_CallsAllHandlers()
    {
        // Arrange
        var services = new ServiceCollection();
        var handler1 = new TestNotificationHandler();
        var handler2 = new TestNotificationHandler();

        services.AddScoped<INotificationHandler<TestNotification>>(_ => handler1);
        services.AddScoped<INotificationHandler<TestNotification>>(_ => handler2);
        services.AddMediator(config => { });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Notify(new TestNotification(), CancellationToken.None);

        // Assert
        handler1.WasCalled.ShouldBeTrue();
        handler2.WasCalled.ShouldBeTrue();
    }
}
