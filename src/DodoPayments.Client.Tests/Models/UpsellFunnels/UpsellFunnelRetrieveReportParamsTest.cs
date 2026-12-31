using System;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Tests.Models.UpsellFunnels;

public class UpsellFunnelRetrieveReportParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new UpsellFunnelRetrieveReportParams
        {
            ID = "id",
            From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = 0,
        };

        string expectedID = "id";
        DateTimeOffset expectedFrom = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedTo = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        int expectedVersion = 0;

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedFrom, parameters.From);
        Assert.Equal(expectedTo, parameters.To);
        Assert.Equal(expectedVersion, parameters.Version);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new UpsellFunnelRetrieveReportParams { ID = "id" };

        Assert.Null(parameters.From);
        Assert.False(parameters.RawQueryData.ContainsKey("from"));
        Assert.Null(parameters.To);
        Assert.False(parameters.RawQueryData.ContainsKey("to"));
        Assert.Null(parameters.Version);
        Assert.False(parameters.RawQueryData.ContainsKey("version"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new UpsellFunnelRetrieveReportParams
        {
            ID = "id",

            // Null should be interpreted as omitted for these properties
            From = null,
            To = null,
            Version = null,
        };

        Assert.Null(parameters.From);
        Assert.False(parameters.RawQueryData.ContainsKey("from"));
        Assert.Null(parameters.To);
        Assert.False(parameters.RawQueryData.ContainsKey("to"));
        Assert.Null(parameters.Version);
        Assert.False(parameters.RawQueryData.ContainsKey("version"));
    }

    [Fact]
    public void Url_Works()
    {
        UpsellFunnelRetrieveReportParams parameters = new()
        {
            ID = "id",
            From = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            To = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            Version = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/upsell-funnels/id/report?from=2019-12-27T18%3a11%3a19.117%2b00%3a00&to=2019-12-27T18%3a11%3a19.117%2b00%3a00&version=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new UpsellFunnelRetrieveReportParams
        {
            ID = "id",
            From = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            To = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Version = 0,
        };

        UpsellFunnelRetrieveReportParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
