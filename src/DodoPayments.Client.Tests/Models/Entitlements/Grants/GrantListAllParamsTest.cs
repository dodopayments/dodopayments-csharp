using System;
using DodoPayments.Client.Models.Entitlements.Grants;

namespace DodoPayments.Client.Tests.Models.Entitlements.Grants;

public class GrantListAllParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantListAllParams
        {
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
        };

        string expectedExternalLicenseID = "external_license_id";
        int expectedPageNumber = 0;
        int expectedPageSize = 0;

        Assert.Equal(expectedExternalLicenseID, parameters.ExternalLicenseID);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new GrantListAllParams { };

        Assert.Null(parameters.ExternalLicenseID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_license_id"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new GrantListAllParams
        {
            // Null should be interpreted as omitted for these properties
            ExternalLicenseID = null,
            PageNumber = null,
            PageSize = null,
        };

        Assert.Null(parameters.ExternalLicenseID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_license_id"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
    }

    [Fact]
    public void Url_Works()
    {
        GrantListAllParams parameters = new()
        {
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/grants?external_license_id=external_license_id&page_number=0&page_size=0"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantListAllParams
        {
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
        };

        GrantListAllParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
