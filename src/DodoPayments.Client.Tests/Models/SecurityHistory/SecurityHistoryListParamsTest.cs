using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.SecurityHistory;

namespace DodoPayments.Client.Tests.Models.SecurityHistory;

public class SecurityHistoryListParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new SecurityHistoryListParams
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CredentialID = ["string"],
            Cursor = "cursor",
            DeviceID = ["string"],
            IPAddress = "ip_address",
            Mode = Mode.Live,
            PageSize = 0,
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
        List<string> expectedDeviceID = ["string"];
        string expectedIPAddress = "ip_address";
        ApiEnum<string, Mode> expectedMode = Mode.Live;
        int expectedPageSize = 0;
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
        Assert.NotNull(parameters.DeviceID);
        Assert.Equal(expectedDeviceID.Count, parameters.DeviceID.Count);
        for (int i = 0; i < expectedDeviceID.Count; i++)
        {
            Assert.Equal(expectedDeviceID[i], parameters.DeviceID[i]);
        }
        Assert.Equal(expectedIPAddress, parameters.IPAddress);
        Assert.Equal(expectedMode, parameters.Mode);
        Assert.Equal(expectedPageSize, parameters.PageSize);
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
        var parameters = new SecurityHistoryListParams { };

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
        Assert.Null(parameters.DeviceID);
        Assert.False(parameters.RawQueryData.ContainsKey("device_id"));
        Assert.Null(parameters.IPAddress);
        Assert.False(parameters.RawQueryData.ContainsKey("ip_address"));
        Assert.Null(parameters.Mode);
        Assert.False(parameters.RawQueryData.ContainsKey("mode"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Surface);
        Assert.False(parameters.RawQueryData.ContainsKey("surface"));
    }

    [Fact]
    public void OptionalNonNullableParamsSetToNullAreNotSet_Works()
    {
        var parameters = new SecurityHistoryListParams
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
            DeviceID = null,
            IPAddress = null,
            Mode = null,
            PageSize = null,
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
        Assert.Null(parameters.DeviceID);
        Assert.False(parameters.RawQueryData.ContainsKey("device_id"));
        Assert.Null(parameters.IPAddress);
        Assert.False(parameters.RawQueryData.ContainsKey("ip_address"));
        Assert.Null(parameters.Mode);
        Assert.False(parameters.RawQueryData.ContainsKey("mode"));
        Assert.Null(parameters.PageSize);
        Assert.False(parameters.RawQueryData.ContainsKey("page_size"));
        Assert.Null(parameters.Surface);
        Assert.False(parameters.RawQueryData.ContainsKey("surface"));
    }

    [Fact]
    public void Url_Works()
    {
        SecurityHistoryListParams parameters = new()
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117+00:00"),
            CredentialID = ["string"],
            Cursor = "cursor",
            DeviceID = ["string"],
            IPAddress = "ip_address",
            Mode = Mode.Live,
            PageSize = 0,
            Surface = [Surface.Dashboard],
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/security-history?action=string&actor_type=merchant_user&actor_user_id=string&category=string&created_at_gte=2019-12-27T18%3a11%3a19.117%2b00%3a00&created_at_lte=2019-12-27T18%3a11%3a19.117%2b00%3a00&credential_id=string&cursor=cursor&device_id=string&ip_address=ip_address&mode=live&page_size=0&surface=dashboard"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new SecurityHistoryListParams
        {
            Action = ["string"],
            ActorType = [ActorType.MerchantUser],
            ActorUserID = ["string"],
            Category = ["string"],
            CreatedAtGte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CreatedAtLte = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            CredentialID = ["string"],
            Cursor = "cursor",
            DeviceID = ["string"],
            IPAddress = "ip_address",
            Mode = Mode.Live,
            PageSize = 0,
            Surface = [Surface.Dashboard],
        };

        SecurityHistoryListParams copied = new(parameters);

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

public class ModeTest : TestBase
{
    [Theory]
    [InlineData(Mode.Live)]
    [InlineData(Mode.Test)]
    public void Validation_Works(Mode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Mode> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Mode.Live)]
    [InlineData(Mode.Test)]
    public void SerializationRoundtrip_Works(Mode rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Mode> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Mode>>(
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
