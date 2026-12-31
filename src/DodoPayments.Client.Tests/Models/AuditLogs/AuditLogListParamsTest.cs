using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Tests.Models.AuditLogs;

public class AuditLogListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AuditLogListParams
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CredentialID = ["string"],
            Cursor = "cursor",
            CustomerEmail = "customer_email",
            HttpMethod = ["string"],
            IPAddress = "ip_address",
            PageSize = 0,
            Search = "search",
            Status = [Status.Pending],
            Surface = [Surface.Dashboard],
        };

        List<string> expectedAction = ["string"];
        List<ApiEnum<string, ActorType>> expectedActorType = [ActorType.MerchantUser];
        List<string> expectedActorUserID = ["string"];
        List<string> expectedCategory = ["string"];
        DateTimeOffset expectedCreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        DateTimeOffset expectedCreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        List<string> expectedCredentialID = ["string"];
        string expectedCursor = "cursor";
        string expectedCustomerEmail = "customer_email";
        List<string> expectedHttpMethod = ["string"];
        string expectedIPAddress = "ip_address";
        int expectedPageSize = 0;
        string expectedSearch = "search";
        List<ApiEnum<string, Status>> expectedStatus = [Status.Pending];
        List<ApiEnum<string, Surface>> expectedSurface = [Surface.Dashboard];

        Assert.NotNull(parameters.Action);
        Assert.Equal(expectedAction.Count, parameters.Action.Count);
        for (int i = 0; i < expectedAction.Count; i++)
        {
            Assert.Equal(expectedAction[i], parameters.Action[i]);
        }
        Assert.NotNull(parameters.ActorType);
        Assert.Equal(expectedActorType.Count, parameters.ActorType.Count);
        for (int i = 0; i < expectedActorType.Count; i++)
        {
            Assert.Equal(expectedActorType[i], parameters.ActorType[i]);
        }
        Assert.NotNull(parameters.ActorUserID);
        Assert.Equal(expectedActorUserID.Count, parameters.ActorUserID.Count);
        for (int i = 0; i < expectedActorUserID.Count; i++)
        {
            Assert.Equal(expectedActorUserID[i], parameters.ActorUserID[i]);
        }
        Assert.NotNull(parameters.Category);
        Assert.Equal(expectedCategory.Count, parameters.Category.Count);
        for (int i = 0; i < expectedCategory.Count; i++)
        {
            Assert.Equal(expectedCategory[i], parameters.Category[i]);
        }
        Assert.Equal(expectedCreatedAtGte, parameters.CreatedAtGte);
        Assert.Equal(expectedCreatedAtLte, parameters.CreatedAtLte);
        Assert.NotNull(parameters.CredentialID);
        Assert.Equal(expectedCredentialID.Count, parameters.CredentialID.Count);
        for (int i = 0; i < expectedCredentialID.Count; i++)
        {
            Assert.Equal(expectedCredentialID[i], parameters.CredentialID[i]);
        }
        Assert.Equal(expectedCursor, parameters.Cursor);
        Assert.Equal(expectedCustomerEmail, parameters.CustomerEmail);
        Assert.NotNull(parameters.HttpMethod);
        Assert.Equal(expectedHttpMethod.Count, parameters.HttpMethod.Count);
        for (int i = 0; i < expectedHttpMethod.Count; i++)
        {
            Assert.Equal(expectedHttpMethod[i], parameters.HttpMethod[i]);
        }
        Assert.Equal(expectedIPAddress, parameters.IPAddress);
        Assert.Equal(expectedPageSize, parameters.PageSize);
        Assert.Equal(expectedSearch, parameters.Search);
        Assert.NotNull(parameters.Status);
        Assert.Equal(expectedStatus.Count, parameters.Status.Count);
        for (int i = 0; i < expectedStatus.Count; i++)
        {
            Assert.Equal(expectedStatus[i], parameters.Status[i]);
        }
        Assert.NotNull(parameters.Surface);
        Assert.Equal(expectedSurface.Count, parameters.Surface.Count);
        for (int i = 0; i < expectedSurface.Count; i++)
        {
            Assert.Equal(expectedSurface[i], parameters.Surface[i]);
        }
    }

    [Fact]
    public void OptionalNonNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new AuditLogListParams { };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawQueryData.ContainsKey("action"));
        Assert.Null(parameters.ActorType);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_type"));
        Assert.Null(parameters.ActorUserID);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_user_id"));
        Assert.Null(parameters.Category);
        Assert.False(parameters.RawQueryData.ContainsKey("category"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.CredentialID);
        Assert.False(parameters.RawQueryData.ContainsKey("credential_id"));
        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.CustomerEmail);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_email"));
        Assert.Null(parameters.HttpMethod);
        Assert.False(parameters.RawQueryData.ContainsKey("http_method"));
        Assert.Null(parameters.IPAddress);
        Assert.False(parameters.RawQueryData.ContainsKey("ip_address"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Search);
        Assert.False(parameters.RawQueryData.ContainsKey("search"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.Surface);
        Assert.False(parameters.RawQueryData.ContainsKey("surface"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new AuditLogListParams
        {
            // Null should be interpreted as omitted for these properties
            Action = null,
            ActorType = null,
            ActorUserID = null,
            Category = null,
            CreatedAtGte = null,
            CreatedAtLte = null,
            CredentialID = null,
            Cursor = null,
            CustomerEmail = null,
            HttpMethod = null,
            IPAddress = null,
            PageSize = null,
            Search = null,
            Status = null,
            Surface = null,
        };

        Assert.Null(parameters.Action);
        Assert.False(parameters.RawQueryData.ContainsKey("action"));
        Assert.Null(parameters.ActorType);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_type"));
        Assert.Null(parameters.ActorUserID);
        Assert.False(parameters.RawQueryData.ContainsKey("actor_user_id"));
        Assert.Null(parameters.Category);
        Assert.False(parameters.RawQueryData.ContainsKey("category"));
        Assert.Null(parameters.CreatedAtGte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_gte"));
        Assert.Null(parameters.CreatedAtLte);
        Assert.False(parameters.RawQueryData.ContainsKey("created_at_lte"));
        Assert.Null(parameters.CredentialID);
        Assert.False(parameters.RawQueryData.ContainsKey("credential_id"));
        Assert.Null(parameters.Cursor);
        Assert.False(parameters.RawQueryData.ContainsKey("cursor"));
        Assert.Null(parameters.CustomerEmail);
        Assert.False(parameters.RawQueryData.ContainsKey("customer_email"));
        Assert.Null(parameters.HttpMethod);
        Assert.False(parameters.RawQueryData.ContainsKey("http_method"));
        Assert.Null(parameters.IPAddress);
        Assert.False(parameters.RawQueryData.ContainsKey("ip_address"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Search);
        Assert.False(parameters.RawQueryData.ContainsKey("search"));
        Assert.Null(parameters.Status);
        Assert.False(parameters.RawQueryData.ContainsKey("status"));
        Assert.Null(parameters.Surface);
        Assert.False(parameters.RawQueryData.ContainsKey("surface"));
    }

    [Fact]
    public void Url_Works()
    {
        AuditLogListParams parameters = new()
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CredentialID = ["string"],
            Cursor = "cursor",
            CustomerEmail = "customer_email",
            HttpMethod = ["string"],
            IPAddress = "ip_address",
            PageSize = 0,
            Search = "search",
            Status = [Status.Pending],
            Surface = [Surface.Dashboard],
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/audit-logs?action=string&actor_type=merchant_user&actor_user_id=string&category=string&created_at_gte=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at_lte=2019-12-27T18%3a11%3a19.117%2b00%3a00&credential_id=string&cursor=cursor&customer_email=customer_email&http_method=string&ip_address=ip_address&page_size=0&search=search&status=pending&surface=dashboard"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AuditLogListParams
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CredentialID = ["string"],
            Cursor = "cursor",
            CustomerEmail = "customer_email",
            HttpMethod = ["string"],
            IPAddress = "ip_address",
            PageSize = 0,
            Search = "search",
            Status = [Status.Pending],
            Surface = [Surface.Dashboard],
        };

        AuditLogListParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}

public class ActorTypeTest : TestBase
{
    [Theory]
    [InlineData(ActorType.MerchantUser)]
    [InlineData(ActorType.ApiKey)]
    [InlineData(ActorType.OAuthClient)]
    [InlineData(ActorType.Customer)]
    [InlineData(ActorType.DodoTeam)]
    [InlineData(ActorType.System)]
    [InlineData(ActorType.ConnectedAccount)]
    public void Validation_Works(ActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActorType> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(ActorType.MerchantUser)]
    [InlineData(ActorType.ApiKey)]
    [InlineData(ActorType.OAuthClient)]
    [InlineData(ActorType.Customer)]
    [InlineData(ActorType.DodoTeam)]
    [InlineData(ActorType.System)]
    [InlineData(ActorType.ConnectedAccount)]
    public void SerializationRoundtrip_Works(ActorType rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, ActorType> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, ActorType>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Pending)]
    [InlineData(Status.Succeeded)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Interrupted)]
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
    [InlineData(Status.Succeeded)]
    [InlineData(Status.Failed)]
    [InlineData(Status.Interrupted)]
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

public class SurfaceTest : TestBase
{
    [Theory]
    [InlineData(Surface.Dashboard)]
    [InlineData(Surface.Api)]
    [InlineData(Surface.Mcp)]
    [InlineData(Surface.Sentra)]
    [InlineData(Surface.CustomerPortal)]
    [InlineData(Surface.DodoInternal)]
    [InlineData(Surface.System)]
    [InlineData(Surface.ConnectedAccountPortal)]
    public void Validation_Works(Surface rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Surface> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Surface>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Surface.Dashboard)]
    [InlineData(Surface.Api)]
    [InlineData(Surface.Mcp)]
    [InlineData(Surface.Sentra)]
    [InlineData(Surface.CustomerPortal)]
    [InlineData(Surface.DodoInternal)]
    [InlineData(Surface.System)]
    [InlineData(Surface.ConnectedAccountPortal)]
    public void SerializationRoundtrip_Works(Surface rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Surface> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Surface>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Surface>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Surface>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
