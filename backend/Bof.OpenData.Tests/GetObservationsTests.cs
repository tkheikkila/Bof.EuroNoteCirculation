using Bof.OpenData.TimeSeries.V4;
using Bof.OpenData.Tests.TestDoubles;
using Mediator;
using Microsoft.Extensions.DependencyInjection;
using Results;
using Shouldly;
using Xunit;

namespace Bof.OpenData.Tests;

public class GetObservationsTests
{
    [Fact]
    public async Task Handle_WithExpectedItemCount_ReturnsResponse()
    {
        // Arrange
        var request = new GetObservations.Request(
            DataSet: "BOF_BKN1_PUBL",
            FromDate: new DateOnly(2025, 1, 1),
            ToDate: new DateOnly(2025, 1, 31));

        var expectedPath = "/v4/observations/BOF_BKN1_PUBL?page=1&pageSize=15&startPeriod=2025-01-01&endPeriod=2025-01-31";

        var response = new GetObservations.Response
        {
            Items = CreateItems(14)
        };

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetObservations.Response, HttpError>.Ok(response));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(request, CancellationToken.None);

        // Assert
        result.Unwrap(out var value, out var error).ShouldBeTrue();
        error.ShouldBeNull();
        value.ShouldBeSameAs(response);
        fake.RequestedPaths.ShouldBe([expectedPath]);
    }

    [Fact]
    public async Task Handle_WhenResponseHasUnexpectedItemCount_ReturnsUnexpectedResponseError()
    {
        // Arrange
        var request = new GetObservations.Request(
            DataSet: "BOF_BKN1_PUBL",
            FromDate: new DateOnly(2025, 1, 1),
            ToDate: new DateOnly(2025, 1, 31));

        var expectedPath = "/v4/observations/BOF_BKN1_PUBL?page=1&pageSize=15&startPeriod=2025-01-01&endPeriod=2025-01-31";

        var response = new GetObservations.Response
        {
            Items = CreateItems(15)
        };

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetObservations.Response, HttpError>.Ok(response));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(request, CancellationToken.None);

        // Assert
        result.Unwrap(out _, out var error).ShouldBeFalse();
        var responseError = error.ShouldBeOfType<HttpError.UnexpectedResponse>();
        responseError.Content.ShouldNotBeNull();
        responseError.Content.ShouldContain("Received maximum number of items");
        fake.RequestedPaths.ShouldBe([expectedPath]);
    }

    [Fact]
    public async Task Handle_WhenClientReturnsError_PassesErrorThrough()
    {
        // Arrange
        var request = new GetObservations.Request(
            DataSet: "BOF_BKN1_PUBL",
            FromDate: new DateOnly(2025, 1, 1),
            ToDate: new DateOnly(2025, 1, 31));

        var expectedPath = "/v4/observations/BOF_BKN1_PUBL?page=1&pageSize=15&startPeriod=2025-01-01&endPeriod=2025-01-31";
        var expectedError = new HttpError.CancelledByTimeout();

        var fake = new FakeBofOpenDataClient();
        fake.Setup(expectedPath, Result<GetObservations.Response, HttpError>.Error(expectedError));

        using var provider = BuildProvider(fake);
        var mediator = provider.GetRequiredService<IMediator>();

        // Act
        var result = await mediator.Send(request, CancellationToken.None);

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

    private static GetObservations.Series[] CreateItems(int count)
    {
        var items = new GetObservations.Series[count];

        for (var i = 0; i < count; i++)
        {
            items[i] = new GetObservations.Series
            {
                DataSet = "BOF_BKN1_PUBL",
                Name = $"Series {i}",
                Observations =
                [
                    new GetObservations.Observation
                    {
                        Period = new DateOnly(2025, 1, 31),
                        PeriodCode = "M2025M01",
                        Value = i + 1
                    }
                ]
            };
        }

        return items;
    }
}
