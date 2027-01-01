using System;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Entitlements.Grants;

namespace DodoPayments.Client.Tests.Models.Entitlements.Grants;

public class GrantListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new GrantListParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
            Status = Status.Pending,
        };

        string expectedID = "ent_jt7jcvI79Xh8eehqgWdcm";
        string expectedCustomerID = "customer_id";
        string expectedExternalLicenseID = "external_license_id";
        int expectedPageNumber = 0;
        int expectedPageSize = 0;
        ApiEnum<string, Status> expectedStatus = Status.Pending;

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedCustomerID, parameters.CustomerID);
        Assert.Equal(expectedExternalLicenseID, parameters.ExternalLicenseID);
        Assert.Equal(expectedPageNumber, parameters.PageNumber);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedStatus, parameters.Status);
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new GrantListParams { ID = "ent_jt7jcvI79Xh8eehqgWdcm" };

        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.ExternalLicenseID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_license_id"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new GrantListParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",

            // Null should be interpreted as omitted for these properties
            CustomerID = null,
            ExternalLicenseID = null,
            PageNumber = null,
            PageSize = null,
            Status = null,
        };

        Assert.Null(parameters.CustomerID);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_id"));
        Assert.Null(parameters.ExternalLicenseID);
        Assert.False(parameters.RawQueryData.ContainsKey("external_license_id"));
        Assert.Null(parameters.PageNumber);
        Assert.False(parameters.RawQueryData.ContainsKey("page_number"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
    }

    [Fact]
    public void Url_Works()
    {
        GrantListParams parameters = new()
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
            Status = Status.Pending,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/ent_jt7jcvI79Xh8eehqgWdcm/grants?customer_id=customer_id&external_license_id=external_license_id&page_number=0&page_size=0&status=Pending"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        GrantListParams parameters = new()
        {
            ID = "../a b?c",
            CustomerID = "customer_id",
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
            Status = Status.Pending,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/entitlements/..%2Fa%20b%3Fc/grants?customer_id=customer_id&external_license_id=external_license_id&page_number=0&page_size=0&status=Pending"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new GrantListParams
        {
            ID = "ent_jt7jcvI79Xh8eehqgWdcm",
            CustomerID = "customer_id",
            ExternalLicenseID = "external_license_id",
            PageNumber = 0,
            PageSize = 0,
            Status = Status.Pending,
        };

        GrantListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Pending)]
    [InlineData(Status.Delivered)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Revoked)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Pending)]
    [InlineData(Status.Delivered)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Revoked)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
