using App.Errors;
using App.Queries;
using App.Tests.TestDoubles;
using Bof.OpenData;
using Bof.OpenData.ReferenceRates.V2;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Results;
using Shouldly;
using Xunit;

namespace App.Tests;

public class QueryCurrentExchangeRatesTests
{
    [Fact]
    public async Task Handle_WithValidRates_ReturnsOnlyEurDenominatedRates()
    {
        // Arrange
        var today = DateOnly.FromDateTime(DateTime.Today);
        var path = $"/referencerates/v2/api/V2?startDate={today:yyyy-MM-dd}&endDate={today:yyyy-MM-dd}";

        var fake = new FakeBofOpenDataClient();
        fake.Setup(path, Result<GetExchangeRates.ExchangeRate[], HttpError>.Ok([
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
                        Date = today,
                        Value = 1.10m
                    }
                ]
            },
            new GetExchangeRates.ExchangeRate
            {
                Currency = "JPY",
                CurrencyDenom = "JPY",
                CurrencyNameFi = "Japanin jeni",
                CurrencyNameSe = "Japansk yen",
                CurrencyNameEn = "Japanese Yen",
                ECBPublished = "true",
                ExchangeRates =
                [
                    new GetExchangeRates.ObservationRate
                    {
                        Date = today,
                        Value = 160.0m
                    }
                ]
            }
        ]));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(QueryCurrentExchangeRates.Request.Instance, CancellationToken.None);

        // Assert
        result.Unwrap(out var response, out var error).ShouldBeTrue();
        error.ShouldBeNull();

        var rates = response.EurExchangeRates.ToArray();
        rates.Length.ShouldBe(1);
        rates[0].Currency.ShouldBe("USD");
        rates[0].Rate.ShouldBe(1.10m);
        rates[0].LocalizedNames["fi"].ShouldBe("Yhdysvaltain dollari");
        rates[0].LocalizedNames["se"].ShouldBe("US-dollar");
        rates[0].LocalizedNames["en"].ShouldBe("US Dollar");
    }

    [Fact]
    public async Task Handle_WhenCancelledByCaller_ReturnsRequestCancelled()
    {
        // Arrange
        var result = await SendWithDependencyError(new HttpError.CancelledByCaller());

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        error.ShouldBeOfType<AppError.RequestCancelled>();
    }

    [Fact]
    public async Task Handle_WhenCancelledByTimeout_ReturnsDependencyTimeout()
    {
        // Arrange
        var result = await SendWithDependencyError(new HttpError.CancelledByTimeout());

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        error.ShouldBeOfType<AppError.DependencyTimeout>();
    }

    [Fact]
    public async Task Handle_WhenNetworkError_ReturnsDependencyUnavailable()
    {
        // Arrange
        var result = await SendWithDependencyError(new HttpError.NetworkError());

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        error.ShouldBeOfType<AppError.DependencyUnavailable>();
    }

    [Fact]
    public async Task Handle_WhenUnexpectedStatusCode_ReturnsDependencyError()
    {
        // Arrange
        var result = await SendWithDependencyError(new HttpError.UnexpectedStatusCode(502, "Bad gateway"));

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        error.ShouldBeOfType<AppError.DependencyError>();
    }

    private static ServiceProvider BuildProvider(FakeBofOpenDataClient fake)
    {
        var services = new ServiceCollection();
        services.AddSingleton<IBofOpenDataClient>(fake);
        services.AddMediator(cfg => cfg
            .RegisterBofOpenDataServices()
            .RegisterAppServices());

        return services.BuildServiceProvider();
    }

    private static async Task<Result<QueryCurrentExchangeRates.Response, AppError>> SendWithDependencyError(HttpError httpError)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var path = $"/referencerates/v2/api/V2?startDate={today:yyyy-MM-dd}&endDate={today:yyyy-MM-dd}";

        var fake = new FakeBofOpenDataClient();
        fake.Setup(path, Result<GetExchangeRates.ExchangeRate[], HttpError>.Error(httpError));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        return await mediator.Send(QueryCurrentExchangeRates.Request.Instance, CancellationToken.None);
    }
}
