using App.Errors;
using App.Queries;
using App.Tests.TestDoubles;
using App.Types;
using Bof.OpenData;
using Bof.OpenData.Constants;
using Bof.OpenData.TimeSeries.V4;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Results;
using Shouldly;
using Xunit;

namespace App.Tests;

public class QueryBankNoteCirculationTests
{
    [Fact]
    public async Task Handle_WithValidObservations_ReturnsSortedDenominationsAndObservations()
    {
        // Arrange
        var start = new DateOnly(2025, 1, 1);
        var end = new DateOnly(2025, 1, 31);
        var path = BuildObservationPath(DataSets.BankNoteCirculation, start, end);

        var fake = new FakeBofOpenDataClient();
        fake.Setup(path, Result<GetObservations.Response, HttpError>.Ok(CreateObservationResponse()));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        var query = new QueryBankNoteCirculation.Query
        {
            StartDate = Option<DateOnly>.Some(start),
            EndDate = Option<DateOnly>.Some(end)
        };

        // Act
        var result = await mediator.Send(query, CancellationToken.None);

        // Assert
        result.Unwrap(out var response, out var error).ShouldBeTrue();
        error.ShouldBeNull();

        var denominations = response.Denominations.ToArray();
        denominations.Select(d => d.Value).ShouldBe([5, 10, 20, 50, 100, 200, 500]);

        foreach (var denomination in denominations)
        {
            denomination.Values.Count.ShouldBe(2);
            denomination.Pieces.Count.ShouldBe(2);

            denomination.Values[0].Period.ShouldBeLessThan(denomination.Values[1].Period);
            denomination.Pieces[0].Period.ShouldBeLessThan(denomination.Pieces[1].Period);
        }
    }

    [Fact]
    public async Task Handle_WhenStartDateAfterEndDate_ReturnsValidationFailureWithoutDependencyCall()
    {
        // Arrange
        var fake = new FakeBofOpenDataClient();
        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        var query = new QueryBankNoteCirculation.Query
        {
            StartDate = Option<DateOnly>.Some(new DateOnly(2025, 2, 1)),
            EndDate = Option<DateOnly>.Some(new DateOnly(2025, 1, 1))
        };

        // Act
        var result = await mediator.Send(query, CancellationToken.None);

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        var validationError = error.ShouldBeOfType<AppError.ValidationFailure>();
        validationError.Errors.ContainsKey("startDate").ShouldBeTrue();
        fake.RequestCount.ShouldBe(0);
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
    public async Task Handle_WhenUnexpectedResponse_ReturnsDependencyError()
    {
        // Arrange
        var result = await SendWithDependencyError(new HttpError.UnexpectedResponse("missing items"));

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

    private static async Task<Result<QueryBankNoteCirculation.Response, AppError>> SendWithDependencyError(HttpError httpError)
    {
        var start = new DateOnly(2025, 1, 1);
        var end = new DateOnly(2025, 1, 31);
        var path = BuildObservationPath(DataSets.BankNoteCirculation, start, end);

        var fake = new FakeBofOpenDataClient();
        fake.Setup(path, Result<GetObservations.Response, HttpError>.Error(httpError));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        var query = new QueryBankNoteCirculation.Query
        {
            StartDate = Option<DateOnly>.Some(start),
            EndDate = Option<DateOnly>.Some(end)
        };

        return await mediator.Send(query, CancellationToken.None);
    }

    private static string BuildObservationPath(string dataSet, DateOnly start, DateOnly end)
    {
        return $"/v4/observations/{dataSet}?page=1&pageSize=15&startPeriod={start:yyyy-MM-dd}&endPeriod={end:yyyy-MM-dd}";
    }

    private static GetObservations.Response CreateObservationResponse()
    {
        var denominations = new[] { 5, 10, 20, 50, 100, 200, 500 };
        var items = new List<GetObservations.Series>();

        foreach (var denomination in denominations)
        {
            items.Add(CreateSeries(denomination, Units.ValueInBasicUnits));
            items.Add(CreateSeries(denomination, Units.Pieces));
        }

        return new GetObservations.Response
        {
            Items = items.ToArray()
        };
    }

    private static GetObservations.Series CreateSeries(int denomination, string unit)
    {
        var name = $"M.FI.NC.BN.EUR.B{denomination}.ALL.{unit}.ST.F.XX";

        return new GetObservations.Series
        {
            DataSet = DataSets.BankNoteCirculation,
            Name = name,
            Observations =
            [
                new GetObservations.Observation
                {
                    Period = new DateOnly(2025, 1, 31),
                    PeriodCode = "M2025M01",
                    Value = denomination * 2
                },
                new GetObservations.Observation
                {
                    Period = new DateOnly(2024, 12, 31),
                    PeriodCode = "M2024M12",
                    Value = denomination
                }
            ]
        };
    }
}
