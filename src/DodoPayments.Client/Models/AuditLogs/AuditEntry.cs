using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using System = System;

namespace DodoPayments.Client.Models.AuditLogs;

/// <summary>
/// One Audit Entry. A text field with no value is null.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<AuditEntry, AuditEntryFromRaw>))]
public sealed record class AuditEntry : JsonModel
{
    public required string ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// The name of the operation, for example `create_refund`.
    /// </summary>
    public required string Action
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("action");
        }
        init { this._rawData.Set("action", value); }
    }

    public required Actor Actor
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Actor>("actor");
        }
        init { this._rawData.Set("actor", value); }
    }

    public required string Category
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("category");
        }
        init { this._rawData.Set("category", value); }
    }

    /// <summary>
    /// The fields that the action changed, each with its value before and after.
    /// </summary>
    public required JsonElement Changes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("changes");
        }
        init { this._rawData.Set("changes", value); }
    }

    public required Context Context
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Context>("context");
        }
        init { this._rawData.Set("context", value); }
    }

    /// <summary>
    /// The time of the request or of the event, in UTC.
    /// </summary>
    public required System::DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<System::DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required Device Device
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Device>("device");
        }
        init { this._rawData.Set("device", value); }
    }

    /// <summary>
    /// The client IP address and its location.
    /// </summary>
    public required IP IP
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<IP>("ip");
        }
        init { this._rawData.Set("ip", value); }
    }

    /// <summary>
    /// The log that holds an Audit Entry.
    /// </summary>
    public required ApiEnum<string, Log> Log
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Log>>("log");
        }
        init { this._rawData.Set("log", value); }
    }

    /// <summary>
    /// The IDs of the objects of the action.
    /// </summary>
    public required IReadOnlyList<string> ObjectIds
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("object_ids");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "object_ids",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required Request Request
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<Request>("request");
        }
        init { this._rawData.Set("request", value); }
    }

    /// <summary>
    /// The status that a read shows. The table stores `interrupted` as `pending`.
    /// </summary>
    public required ApiEnum<string, AuditEntryStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AuditEntryStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// One sentence that gives the action of the Actor.
    /// </summary>
    public required string Summary
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("summary");
        }
        init { this._rawData.Set("summary", value); }
    }

    /// <summary>
    /// The Surface of an Audit Entry.
    /// </summary>
    public required ApiEnum<string, AuditEntrySurface> Surface
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AuditEntrySurface>>("surface");
        }
        init { this._rawData.Set("surface", value); }
    }

    /// <summary>
    /// Null for an entry with no error.
    /// </summary>
    public Error? Error
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Error>("error");
        }
        init { this._rawData.Set("error", value); }
    }

    /// <summary>
    /// Null for an entry with no recorded response.
    /// </summary>
    public Response? Response
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Response>("response");
        }
        init { this._rawData.Set("response", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.Action;
        this.Actor.Validate();
        _ = this.Category;
        _ = this.Changes;
        this.Context.Validate();
        _ = this.CreatedAt;
        this.Device.Validate();
        this.IP.Validate();
        this.Log.Validate();
        _ = this.ObjectIds;
        this.Request.Validate();
        this.Status.Validate();
        _ = this.Summary;
        this.Surface.Validate();
        this.Error?.Validate();
        this.Response?.Validate();
    }

    public AuditEntry() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public AuditEntry(AuditEntry auditEntry)
        : base(auditEntry) { }
#pragma warning restore CS8618

    public AuditEntry(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    AuditEntry(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AuditEntryFromRaw.FromRawUnchecked"/>
    public static AuditEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AuditEntryFromRaw : IFromRawJson<AuditEntry>
{
    /// <inheritdoc/>
    public AuditEntry FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        AuditEntry.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Actor, ActorFromRaw>))]
public sealed record class Actor : JsonModel
{
    /// <summary>
    /// The type of the Actor of an Audit Entry.
    /// </summary>
    public required ApiEnum<string, global::DodoPayments.Client.Models.AuditLogs.Type> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, global::DodoPayments.Client.Models.AuditLogs.Type>
            >("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// The ID of the API key or of the OAuth client.
    /// </summary>
    public string? CredentialID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credential_id");
        }
        init { this._rawData.Set("credential_id", value); }
    }

    public string? CredentialName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("credential_name");
        }
        init { this._rawData.Set("credential_name", value); }
    }

    public string? CustomerID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_id");
        }
        init { this._rawData.Set("customer_id", value); }
    }

    /// <summary>
    /// For a `customer` Actor, the email of the customer.
    /// </summary>
    public string? Email
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("email");
        }
        init { this._rawData.Set("email", value); }
    }

    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    public string? Role
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("role");
        }
        init { this._rawData.Set("role", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.Type.Validate();
        _ = this.CredentialID;
        _ = this.CredentialName;
        _ = this.CustomerID;
        _ = this.Email;
        _ = this.Name;
        _ = this.Role;
    }

    public Actor() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Actor(Actor actor)
        : base(actor) { }
#pragma warning restore CS8618

    public Actor(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Actor(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ActorFromRaw.FromRawUnchecked"/>
    public static Actor FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Actor(ApiEnum<string, global::DodoPayments.Client.Models.AuditLogs.Type> type)
        : this()
    {
        this.Type = type;
    }
}

class ActorFromRaw : IFromRawJson<Actor>
{
    /// <inheritdoc/>
    public Actor FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Actor.FromRawUnchecked(rawData);
}

/// <summary>
/// The type of the Actor of an Audit Entry.
/// </summary>
[JsonConverter(typeof(TypeConverter))]
public enum Type
{
    MerchantUser,
    ApiKey,
    OAuthClient,
    Customer,
    DodoTeam,
    System,
    ConnectedAccount,
}

sealed class TypeConverter : JsonConverter<global::DodoPayments.Client.Models.AuditLogs.Type>
{
    public override global::DodoPayments.Client.Models.AuditLogs.Type Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "merchant_user" => global::DodoPayments.Client.Models.AuditLogs.Type.MerchantUser,
            "api_key" => global::DodoPayments.Client.Models.AuditLogs.Type.ApiKey,
            "oauth_client" => global::DodoPayments.Client.Models.AuditLogs.Type.OAuthClient,
            "customer" => global::DodoPayments.Client.Models.AuditLogs.Type.Customer,
            "dodo_team" => global::DodoPayments.Client.Models.AuditLogs.Type.DodoTeam,
            "system" => global::DodoPayments.Client.Models.AuditLogs.Type.System,
            "connected_account" => global::DodoPayments
                .Client
                .Models
                .AuditLogs
                .Type
                .ConnectedAccount,
            _ => (global::DodoPayments.Client.Models.AuditLogs.Type)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        global::DodoPayments.Client.Models.AuditLogs.Type value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                global::DodoPayments.Client.Models.AuditLogs.Type.MerchantUser => "merchant_user",
                global::DodoPayments.Client.Models.AuditLogs.Type.ApiKey => "api_key",
                global::DodoPayments.Client.Models.AuditLogs.Type.OAuthClient => "oauth_client",
                global::DodoPayments.Client.Models.AuditLogs.Type.Customer => "customer",
                global::DodoPayments.Client.Models.AuditLogs.Type.DodoTeam => "dodo_team",
                global::DodoPayments.Client.Models.AuditLogs.Type.System => "system",
                global::DodoPayments.Client.Models.AuditLogs.Type.ConnectedAccount =>
                    "connected_account",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Context, ContextFromRaw>))]
public sealed record class Context : JsonModel
{
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    public string? BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    /// <summary>
    /// Null for an entry with no mode. Such an entry is in each mode.
    /// </summary>
    public bool? LiveMode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<bool>("live_mode");
        }
        init { this._rawData.Set("live_mode", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        _ = this.BrandID;
        _ = this.LiveMode;
    }

    public Context() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Context(Context context)
        : base(context) { }
#pragma warning restore CS8618

    public Context(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Context(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ContextFromRaw.FromRawUnchecked"/>
    public static Context FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Context(string businessID)
        : this()
    {
        this.BusinessID = businessID;
    }
}

class ContextFromRaw : IFromRawJson<Context>
{
    /// <inheritdoc/>
    public Context FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Context.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Device, DeviceFromRaw>))]
public sealed record class Device : JsonModel
{
    /// <summary>
    /// A hash of the Device ID.
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    public string? UserAgent
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("user_agent");
        }
        init { this._rawData.Set("user_agent", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ID;
        _ = this.UserAgent;
    }

    public Device() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Device(Device device)
        : base(device) { }
#pragma warning restore CS8618

    public Device(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Device(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DeviceFromRaw.FromRawUnchecked"/>
    public static Device FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DeviceFromRaw : IFromRawJson<Device>
{
    /// <inheritdoc/>
    public Device FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Device.FromRawUnchecked(rawData);
}

/// <summary>
/// The client IP address and its location.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<IP, IPFromRaw>))]
public sealed record class IP : JsonModel
{
    public string? Address
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("address");
        }
        init { this._rawData.Set("address", value); }
    }

    public string? City
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("city");
        }
        init { this._rawData.Set("city", value); }
    }

    public string? Country
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("country");
        }
        init { this._rawData.Set("country", value); }
    }

    public double? Latitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("latitude");
        }
        init { this._rawData.Set("latitude", value); }
    }

    public double? Longitude
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<double>("longitude");
        }
        init { this._rawData.Set("longitude", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Address;
        _ = this.City;
        _ = this.Country;
        _ = this.Latitude;
        _ = this.Longitude;
    }

    public IP() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IP(IP ip)
        : base(ip) { }
#pragma warning restore CS8618

    public IP(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IP(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IPFromRaw.FromRawUnchecked"/>
    public static IP FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IPFromRaw : IFromRawJson<IP>
{
    /// <inheritdoc/>
    public IP FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        IP.FromRawUnchecked(rawData);
}

/// <summary>
/// The log that holds an Audit Entry.
/// </summary>
[JsonConverter(typeof(LogConverter))]
public enum Log
{
    Security,
    Audit,
}

sealed class LogConverter : JsonConverter<Log>
{
    public override Log Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "security" => Log.Security,
            "audit" => Log.Audit,
            _ => (Log)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Log value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Log.Security => "security",
                Log.Audit => "audit",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

[JsonConverter(typeof(JsonModelConverter<Request, RequestFromRaw>))]
public sealed record class Request : JsonModel
{
    /// <summary>
    /// The size of the request body in bytes.
    /// </summary>
    public required int BodyBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("body_bytes");
        }
        init { this._rawData.Set("body_bytes", value); }
    }

    /// <summary>
    /// The request ID.
    /// </summary>
    public string? ID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("id");
        }
        init { this._rawData.Set("id", value); }
    }

    /// <summary>
    /// Only the detail route gives this field. Null for an entry with no stored body.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init { this._rawData.Set("body", value); }
    }

    public string? Endpoint
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("endpoint");
        }
        init { this._rawData.Set("endpoint", value); }
    }

    /// <summary>
    /// Only the detail route gives this field. Null for an entry with no stored headers.
    /// </summary>
    public JsonElement? Headers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("headers");
        }
        init { this._rawData.Set("headers", value); }
    }

    /// <summary>
    /// Null for an entry with no request.
    /// </summary>
    public string? Method
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("method");
        }
        init { this._rawData.Set("method", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BodyBytes;
        _ = this.ID;
        _ = this.Body;
        _ = this.Endpoint;
        _ = this.Headers;
        _ = this.Method;
    }

    public Request() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Request(Request request)
        : base(request) { }
#pragma warning restore CS8618

    public Request(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Request(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="RequestFromRaw.FromRawUnchecked"/>
    public static Request FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public Request(int bodyBytes)
        : this()
    {
        this.BodyBytes = bodyBytes;
    }
}

class RequestFromRaw : IFromRawJson<Request>
{
    /// <inheritdoc/>
    public Request FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Request.FromRawUnchecked(rawData);
}

/// <summary>
/// The status that a read shows. The table stores `interrupted` as `pending`.
/// </summary>
[JsonConverter(typeof(AuditEntryStatusConverter))]
public enum AuditEntryStatus
{
    Pending,
    Succeeded,
    Failed,
    Interrupted,
}

sealed class AuditEntryStatusConverter : JsonConverter<AuditEntryStatus>
{
    public override AuditEntryStatus Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "pending" => AuditEntryStatus.Pending,
            "succeeded" => AuditEntryStatus.Succeeded,
            "failed" => AuditEntryStatus.Failed,
            "interrupted" => AuditEntryStatus.Interrupted,
            _ => (AuditEntryStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AuditEntryStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AuditEntryStatus.Pending => "pending",
                AuditEntryStatus.Succeeded => "succeeded",
                AuditEntryStatus.Failed => "failed",
                AuditEntryStatus.Interrupted => "interrupted",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The Surface of an Audit Entry.
/// </summary>
[JsonConverter(typeof(AuditEntrySurfaceConverter))]
public enum AuditEntrySurface
{
    Dashboard,
    Api,
    Mcp,
    Sentra,
    CustomerPortal,
    DodoInternal,
    System,
    ConnectedAccountPortal,
}

sealed class AuditEntrySurfaceConverter : JsonConverter<AuditEntrySurface>
{
    public override AuditEntrySurface Read(
        ref Utf8JsonReader reader,
        System::Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "dashboard" => AuditEntrySurface.Dashboard,
            "api" => AuditEntrySurface.Api,
            "mcp" => AuditEntrySurface.Mcp,
            "sentra" => AuditEntrySurface.Sentra,
            "customer_portal" => AuditEntrySurface.CustomerPortal,
            "dodo_internal" => AuditEntrySurface.DodoInternal,
            "system" => AuditEntrySurface.System,
            "connected_account_portal" => AuditEntrySurface.ConnectedAccountPortal,
            _ => (AuditEntrySurface)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AuditEntrySurface value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AuditEntrySurface.Dashboard => "dashboard",
                AuditEntrySurface.Api => "api",
                AuditEntrySurface.Mcp => "mcp",
                AuditEntrySurface.Sentra => "sentra",
                AuditEntrySurface.CustomerPortal => "customer_portal",
                AuditEntrySurface.DodoInternal => "dodo_internal",
                AuditEntrySurface.System => "system",
                AuditEntrySurface.ConnectedAccountPortal => "connected_account_portal",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// Null for an entry with no error.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Error, ErrorFromRaw>))]
public sealed record class Error : JsonModel
{
    public string? Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    public string? Message
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("message");
        }
        init { this._rawData.Set("message", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Code;
        _ = this.Message;
    }

    public Error() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Error(Error error)
        : base(error) { }
#pragma warning restore CS8618

    public Error(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Error(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ErrorFromRaw.FromRawUnchecked"/>
    public static Error FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ErrorFromRaw : IFromRawJson<Error>
{
    /// <inheritdoc/>
    public Error FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Error.FromRawUnchecked(rawData);
}

/// <summary>
/// Null for an entry with no recorded response.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Response, ResponseFromRaw>))]
public sealed record class Response : JsonModel
{
    /// <summary>
    /// The size of the response body in bytes.
    /// </summary>
    public required int BodyBytes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("body_bytes");
        }
        init { this._rawData.Set("body_bytes", value); }
    }

    public required int HttpStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("http_status");
        }
        init { this._rawData.Set("http_status", value); }
    }

    /// <summary>
    /// Only the detail route gives this field. Null for an entry with no stored body.
    /// </summary>
    public string? Body
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("body");
        }
        init { this._rawData.Set("body", value); }
    }

    /// <summary>
    /// Only the detail route gives this field. Null for an entry with no stored headers.
    /// </summary>
    public JsonElement? Headers
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("headers");
        }
        init { this._rawData.Set("headers", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BodyBytes;
        _ = this.HttpStatus;
        _ = this.Body;
        _ = this.Headers;
    }

    public Response() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Response(Response response)
        : base(response) { }
#pragma warning restore CS8618

    public Response(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Response(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ResponseFromRaw.FromRawUnchecked"/>
    public static Response FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ResponseFromRaw : IFromRawJson<Response>
{
    /// <inheritdoc/>
    public Response FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Response.FromRawUnchecked(rawData);
}
