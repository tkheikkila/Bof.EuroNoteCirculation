using Bof.OpenData.ReferenceRates.V2;
using Bof.OpenData.Tests.TestDoubles;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Results;
using Shouldly;
using Xunit;

namespace Bof.OpenData.Tests;

public class GetExchangeRatesTests
{
    [Fact]
    public async Task Handle_WithAllQueryParameters_BuildsExpectedPathAndReturnsResponse()
    {
        // Arrange
        var expectedPath = "/referencerates/v2/api/V2?type=daily&startDate=2025-01-01&endDate=2025-01-31&currencies=USD,SEK&includeNonECBPublCur=true";
        var expectedRates =
            new[]
            {
                new GetExchangeRates.ExchangeRate
                {
                    Currency = "USD",
                    CurrencyDenom = "EUR",
                    CurrencyNameFi = "Yhdysvaltain dollari",
                    CurrencyNameSe = "US-dollar",
                    CurrencyNameEn = "US Dollar",
                    ECBPublished = "true",
                    ExchangeRates =
                    [
                        new GetExchangeRates.ObservationRate
                        {
                            Date = new DateOnly(2025, 1, 31),
                            Value = 1.10m
                        }
                    ]
                }
            };

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetExchangeRates.ExchangeRate[], HttpError>.Ok(expectedRates));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        var request = new GetExchangeRates.Request
        {
            Type = "daily",
            StartDate = new DateOnly(2025, 1, 1),
            EndDate = new DateOnly(2025, 1, 31),
            Currencies = ["USD", "SEK"],
            IncludeCurrenciesNotPublishedByEcb = true,
        };

        // Act
        var result = await mediator.Send(request, CancellationToken.None);

        // Assert
        result.Unwrap(out var rates, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        rates.ShouldBeSameAs(expectedRates);
        fake.RequestedPaths.ShouldBe([expectedPath]);
    }

    [Fact]
    public async Task Handle_WithDefaultRequest_UsesPathWithoutQueryString()
    {
        // Arrange
        const string expectedPath = "/referencerates/v2/api/V2";
        var expectedRates = Array.Empty<GetExchangeRates.ExchangeRate>();

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetExchangeRates.ExchangeRate[], HttpError>.Ok(expectedRates));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(new GetExchangeRates.Request(), CancellationToken.None);

        // Assert
        result.Unwrap(out var rates, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        rates.ShouldBeSameAs(expectedRates);
        fake.RequestedPaths.ShouldBe([expectedPath]);
    }

    [Fact]
    public async Task Handle_WhenClientReturnsError_PassesErrorThrough()
    {
        // Arrange
        const string expectedPath = "/referencerates/v2/api/V2";
        var expectedError = new HttpError.NetworkError();

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetExchangeRates.ExchangeRate[], HttpError>.Error(expectedError));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(new GetExchangeRates.Request(), CancellationToken.None);

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        error.ShouldBeSameAs(expectedError);
        fake.RequestedPaths.ShouldBe([expectedPath]);
    }

    private static ServiceProvider BuildProvider(FakeBofOpenDataClient fake)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IBofOpenDataClient>(fake);
        services.AddMediator(cfg => cfg.RegisterBofOpenDataServices());
        return services.BuildServiceProvider();
    }
}
