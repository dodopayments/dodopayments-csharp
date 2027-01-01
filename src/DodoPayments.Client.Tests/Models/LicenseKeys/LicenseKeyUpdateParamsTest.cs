using System;
using DodoPayments.Client.Models.LicenseKeys;

namespace DodoPayments.Client.Tests.Models.LicenseKeys;

public class LicenseKeyUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new LicenseKeyUpdateParams
        {
            ID = "lic_7namTC0VcgrnzrF3GTSwB",
            ActivationsLimit = 0,
            Disabled = true,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        string expectedID = "lic_7namTC0VcgrnzrF3GTSwB";
        int expectedActivationsLimit = 0;
        bool expectedDisabled = true;
        DateTimeOffset expectedExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedActivationsLimit, parameters.ActivationsLimit);
        Assert.Equal(expectedDisabled, parameters.Disabled);
        Assert.Equal(expectedExpiresAt, parameters.ExpiresAt);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new LicenseKeyUpdateParams { ID = "lic_7namTC0VcgrnzrF3GTSwB" };

        Assert.Null(parameters.ActivationsLimit);
        Assert.False(parameters.RawBodyData.ContainsKey("activations_limit"));
        Assert.Null(parameters.Disabled);
        Assert.False(parameters.RawBodyData.ContainsKey("disabled"));
        Assert.Null(parameters.ExpiresAt);
        Assert.False(parameters.RawBodyData.ContainsKey("expires_at"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new LicenseKeyUpdateParams
        {
            ID = "lic_7namTC0VcgrnzrF3GTSwB",

            ActivationsLimit = null,
            Disabled = null,
            ExpiresAt = null,
        };

        Assert.Null(parameters.ActivationsLimit);
        Assert.True(parameters.RawBodyData.ContainsKey("activations_limit"));
        Assert.Null(parameters.Disabled);
        Assert.True(parameters.RawBodyData.ContainsKey("disabled"));
        Assert.Null(parameters.ExpiresAt);
        Assert.True(parameters.RawBodyData.ContainsKey("expires_at"));
    }

    [Fact]
    public void Url_Works()
    {
        LicenseKeyUpdateParams parameters = new() { ID = "lic_7namTC0VcgrnzrF3GTSwB" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/license_keys/lic_7namTC0VcgrnzrF3GTSwB"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        LicenseKeyUpdateParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/license_keys/..%2Fa%20b%3Fc"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new LicenseKeyUpdateParams
        {
            ID = "lic_7namTC0VcgrnzrF3GTSwB",
            ActivationsLimit = 0,
            Disabled = true,
            ExpiresAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
        };

        LicenseKeyUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
