using Microsoft.Extensions.DependencyInjection;
using Shouldly;
using Xunit;

namespace Mediator.Tests;

public class TestRequestForAssembly : IRequest<int>;

public class TestRequestHandlerForAssembly : IRequestHandler<TestRequestForAssembly, int>
{
    public ValueTask<int> Handle(TestRequestForAssembly request, CancellationToken ct)
    {
        return ValueTask.FromResult(42);
    }
}

public class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddMediator_RegistersMediatorAsScoped()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestRequestHandler));
        });

        // Assert
        var provider = services.BuildServiceProvider();
        var mediator1 = provider.CreateScope().ServiceProvider.GetRequiredService<IMediator>();
        var mediator2 = provider.CreateScope().ServiceProvider.GetRequiredService<IMediator>();

        mediator1.ShouldNotBeSameAs(mediator2);
    }

    [Fact]
    public void AddHandler_WithValidHandler_Succeeds()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        services.AddMediator(config =>
        {
            config.AddHandler(typeof(TestRequestHandler));
        });

        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        mediator.ShouldNotBeNull();
    }

    [Fact]
    public void AddHandler_WithGenericType_ThrowsArgumentException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        Should.Throw<ArgumentException>(() =>
        {
            services.AddMediator(config =>
            {
                config.AddHandler(typeof(List<>));
            });
        });
    }

    [Fact]
    public void AddHandler_WithInterfaceType_ThrowsArgumentException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        Should.Throw<ArgumentException>(() =>
        {
            services.AddMediator(config =>
            {
                config.AddHandler(typeof(IRequestHandler<,>));
            });
        });
    }

    [Fact]
    public void AddHandler_WithAbstractType_ThrowsArgumentException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        Should.Throw<ArgumentException>(() =>
        {
            services.AddMediator(config =>
            {
                config.AddHandler(typeof(AbstractHandler));
            });
        });
    }

    [Fact]
    public void AddHandler_WithValueType_ThrowsArgumentException()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act & Assert
        Should.Throw<ArgumentException>(() =>
        {
            services.AddMediator(config =>
            {
                config.AddHandler(typeof(int));
            });
        });
    }

    [Fact]
    public void AddFromAssembly_WithValidAssembly_RegistersHandlers()
    {
        // Arrange
        var services = new ServiceCollection();
        var assembly = typeof(TestRequestHandlerForAssembly).Assembly;

        // Act
        services.AddMediator(config =>
        {
            config.AddHandlersFromAssembly(assembly);
        });

        // Assert
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        mediator.ShouldNotBeNull();
    }

    [Fact]
    public void AddMediator_ReturnsServiceCollection()
    {
        // Arrange
        var services = new ServiceCollection();

        // Act
        var result = services.AddMediator(config => { });

        // Assert
        result.ShouldNotBeNull();
    }

    [Fact]
    public async Task AddFromAssembly_WithValidAssembly_AddsPrivateNestedHandlers()
    {
        // Arrange
        const string expectedResult = "ResponseFromHandler";
        var services = new ServiceCollection();
        var assembly = typeof(PrivateNestedHandler).Assembly;

        // Act
        services.AddMediator(config => config.AddHandlersFromAssembly(assembly));
        var provider = services.BuildServiceProvider();
        var mediator = provider.GetRequiredService<IMediator>();
        var result = await mediator.Send(new PrivateNestedRequest(expectedResult), CancellationToken.None);

        // Assert
        result.ShouldBe(expectedResult);
    }

    private sealed record PrivateNestedRequest(string Result) : IRequest<string>;
    private sealed class PrivateNestedHandler : IRequestHandler<PrivateNestedRequest, string>
    {
        public async ValueTask<string> Handle(PrivateNestedRequest request, CancellationToken ct)
        {
            return request.Result;
        }
    }
}

file abstract class AbstractHandler;
