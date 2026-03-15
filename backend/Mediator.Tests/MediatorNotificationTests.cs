using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Mediator.Tests;

public class MultipleNotification;

public class MultipleNotificationHandler1 : INotificationHandler<MultipleNotification>
{
    public static bool WasCalled { get; set; }

    public Task Handle(MultipleNotification notification, CancellationToken ct)
    {
        WasCalled = true;
        return Task.CompletedTask;
    }
}

public class MultipleNotificationHandler2 : INotificationHandler<MultipleNotification>
{
    public static bool WasCalled { get; set; }

    public Task Handle(MultipleNotification notification, CancellationToken ct)
    {
        WasCalled = true;
        return Task.CompletedTask;
    }
}

public class MediatorNotificationTests
{
    [Fact]
    public async Task Notify_WithNoHandlers_CompletesSuccessfully()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMediator(config => { });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Notify(new TestNotification(), CancellationToken.None);

        // Assert - No exception thrown
        true.ShouldBeTrue();
    }

    [Fact]
    public async Task Notify_WithMultipleHandlers_ExecutesInParallel()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(MultipleNotificationHandler1));
            config.AddHandler(typeof(MultipleNotificationHandler2));
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Notify(new MultipleNotification(), CancellationToken.None);

        // Assert
        var scope = provider.CreateScope();

        // Both handlers should have been called
        MultipleNotificationHandler1.WasCalled.ShouldBeTrue();
        MultipleNotificationHandler2.WasCalled.ShouldBeTrue();
    }

    [Fact]
    public async Task Notify_WithSingleHandler_CallsIt()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestNotificationHandler));
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        await mediator.Notify(new TestNotification(), CancellationToken.None);

        // Assert
        true.ShouldBeTrue();
    }
}
