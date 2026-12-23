using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Misc;
using Payments = DodoPayments.Client.Models.Payments;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionExpiredWebhookEvent,
        CheckoutSessionExpiredWebhookEventFromRaw
    >)
)]
public sealed record class CheckoutSessionExpiredWebhookEvent : JsonModel
{
    /// <summary>
    /// The business identifier
    /// </summary>
    public required string BusinessID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("business_id");
        }
        init { this._rawData.Set("business_id", value); }
    }

    /// <summary>
    /// The webhook payload of a checkout session. It has no phone number and no
    /// tax ID.
    /// </summary>
    public required CheckoutSessionExpiredWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CheckoutSessionExpiredWebhookEventData>("data");
        }
        init { this._rawData.Set("data", value); }
    }

    /// <summary>
    /// The timestamp of when the event occurred
    /// </summary>
    public required DateTimeOffset Timestamp
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("timestamp");
        }
        init { this._rawData.Set("timestamp", value); }
    }

    /// <summary>
    /// The event type
    /// </summary>
    public JsonElement Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<JsonElement>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.BusinessID;
        this.Data.Validate();
        _ = this.Timestamp;
        if (
            !JsonElement.DeepEquals(
                this.Type,
                JsonSerializer.SerializeToElement("checkout_session.expired")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public CheckoutSessionExpiredWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("checkout_session.expired");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionExpiredWebhookEvent(
        CheckoutSessionExpiredWebhookEvent checkoutSessionExpiredWebhookEvent
    )
        : base(checkoutSessionExpiredWebhookEvent) { }
#pragma warning restore CS8618

    public CheckoutSessionExpiredWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("checkout_session.expired");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionExpiredWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionExpiredWebhookEventFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionExpiredWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionExpiredWebhookEventFromRaw : IFromRawJson<CheckoutSessionExpiredWebhookEvent>
{
    /// <inheritdoc/>
    public CheckoutSessionExpiredWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionExpiredWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The webhook payload of a checkout session. It has no phone number and no tax ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionExpiredWebhookEventData,
        CheckoutSessionExpiredWebhookEventDataFromRaw
    >)
)]
public sealed record class CheckoutSessionExpiredWebhookEventData : JsonModel
{
    public required CheckoutSessionExpiredWebhookEventDataBillingAddress BillingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CheckoutSessionExpiredWebhookEventDataBillingAddress>(
                "billing_address"
            );
        }
        init { this._rawData.Set("billing_address", value); }
    }

    public required string CheckoutSessionID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("checkout_session_id");
        }
        init { this._rawData.Set("checkout_session_id", value); }
    }

    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    public required IReadOnlyList<string> DiscountCodes
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("discount_codes");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "discount_codes",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required DateTimeOffset ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    /// <summary>
    /// The source of a checkout session.
    /// </summary>
    public required ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin> Origin
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionExpiredWebhookEventDataOrigin>
            >("origin");
        }
        init { this._rawData.Set("origin", value); }
    }

    public required IReadOnlyList<CheckoutSessionExpiredWebhookEventDataProductCart> ProductCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CheckoutSessionExpiredWebhookEventDataProductCart>
            >("product_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CheckoutSessionExpiredWebhookEventDataProductCart>>(
                "product_cart",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType> SessionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionExpiredWebhookEventDataSessionType>
            >("session_type");
        }
        init { this._rawData.Set("session_type", value); }
    }

    /// <summary>
    /// The state of a checkout session for a webhook.
    /// </summary>
    public required ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionExpiredWebhookEventDataStatus>
            >("status");
        }
        init { this._rawData.Set("status", value); }
    }

    public required DateTimeOffset UpdatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("updated_at");
        }
        init { this._rawData.Set("updated_at", value); }
    }

    public ApiEnum<string, Currency>? BillingCurrency
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Currency>>("billing_currency");
        }
        init { this._rawData.Set("billing_currency", value); }
    }

    /// <summary>
    /// The email that the buyer entered, else the email that the merchant set.
    /// </summary>
    public string? CustomerEmail
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_email");
        }
        init { this._rawData.Set("customer_email", value); }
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
    /// The name that the buyer entered, else the name that the merchant set.
    /// </summary>
    public string? CustomerName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("customer_name");
        }
        init { this._rawData.Set("customer_name", value); }
    }

    public JsonElement? Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<JsonElement>("metadata");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set("metadata", value);
        }
    }

    /// <summary>
    /// The payment that decides the outcome of the session: a succeeded payment,
    /// else the newest attempt.
    /// </summary>
    public string? PaymentID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("payment_id");
        }
        init { this._rawData.Set("payment_id", value); }
    }

    public ApiEnum<string, Payments::IntentStatus>? PaymentStatus
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, Payments::IntentStatus>>(
                "payment_status"
            );
        }
        init { this._rawData.Set("payment_status", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        this.BillingAddress.Validate();
        _ = this.CheckoutSessionID;
        _ = this.CreatedAt;
        _ = this.DiscountCodes;
        _ = this.ExpiresAt;
        this.Origin.Validate();
        foreach (var item in this.ProductCart)
        {
            item.Validate();
        }
        this.SessionType.Validate();
        this.Status.Validate();
        _ = this.UpdatedAt;
        this.BillingCurrency?.Validate();
        _ = this.CustomerEmail;
        _ = this.CustomerID;
        _ = this.CustomerName;
        _ = this.Metadata;
        _ = this.PaymentID;
        this.PaymentStatus?.Validate();
    }

    public CheckoutSessionExpiredWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionExpiredWebhookEventData(
        CheckoutSessionExpiredWebhookEventData checkoutSessionExpiredWebhookEventData
    )
        : base(checkoutSessionExpiredWebhookEventData) { }
#pragma warning restore CS8618

    public CheckoutSessionExpiredWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionExpiredWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionExpiredWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionExpiredWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionExpiredWebhookEventDataFromRaw
    : IFromRawJson<CheckoutSessionExpiredWebhookEventData>
{
    /// <inheritdoc/>
    public CheckoutSessionExpiredWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionExpiredWebhookEventData.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionExpiredWebhookEventDataBillingAddress,
        CheckoutSessionExpiredWebhookEventDataBillingAddressFromRaw
    >)
)]
public sealed record class CheckoutSessionExpiredWebhookEventDataBillingAddress : JsonModel
{
    public string? City
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("city");
        }
        init { this._rawData.Set("city", value); }
    }

    /// <summary>
    /// ISO country code alpha2 variant
    /// </summary>
    public ApiEnum<string, CountryCode>? Country
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<ApiEnum<string, CountryCode>>("country");
        }
        init { this._rawData.Set("country", value); }
    }

    public string? State
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("state");
        }
        init { this._rawData.Set("state", value); }
    }

    public string? Street
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("street");
        }
        init { this._rawData.Set("street", value); }
    }

    public string? Zipcode
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("zipcode");
        }
        init { this._rawData.Set("zipcode", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.City;
        this.Country?.Validate();
        _ = this.State;
        _ = this.Street;
        _ = this.Zipcode;
    }

    public CheckoutSessionExpiredWebhookEventDataBillingAddress() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionExpiredWebhookEventDataBillingAddress(
        CheckoutSessionExpiredWebhookEventDataBillingAddress checkoutSessionExpiredWebhookEventDataBillingAddress
    )
        : base(checkoutSessionExpiredWebhookEventDataBillingAddress) { }
#pragma warning restore CS8618

    public CheckoutSessionExpiredWebhookEventDataBillingAddress(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionExpiredWebhookEventDataBillingAddress(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionExpiredWebhookEventDataBillingAddressFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionExpiredWebhookEventDataBillingAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionExpiredWebhookEventDataBillingAddressFromRaw
    : IFromRawJson<CheckoutSessionExpiredWebhookEventDataBillingAddress>
{
    /// <inheritdoc/>
    public CheckoutSessionExpiredWebhookEventDataBillingAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionExpiredWebhookEventDataBillingAddress.FromRawUnchecked(rawData);
}

/// <summary>
/// The source of a checkout session.
/// </summary>
[JsonConverter(typeof(CheckoutSessionExpiredWebhookEventDataOriginConverter))]
public enum CheckoutSessionExpiredWebhookEventDataOrigin
{
    Merchant,
    Recovery,
    Dunning,
}

sealed class CheckoutSessionExpiredWebhookEventDataOriginConverter
    : JsonConverter<CheckoutSessionExpiredWebhookEventDataOrigin>
{
    public override CheckoutSessionExpiredWebhookEventDataOrigin Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "merchant" => CheckoutSessionExpiredWebhookEventDataOrigin.Merchant,
            "recovery" => CheckoutSessionExpiredWebhookEventDataOrigin.Recovery,
            "dunning" => CheckoutSessionExpiredWebhookEventDataOrigin.Dunning,
            _ => (CheckoutSessionExpiredWebhookEventDataOrigin)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionExpiredWebhookEventDataOrigin value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionExpiredWebhookEventDataOrigin.Merchant => "merchant",
                CheckoutSessionExpiredWebhookEventDataOrigin.Recovery => "recovery",
                CheckoutSessionExpiredWebhookEventDataOrigin.Dunning => "dunning",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// One product line of a checkout session.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionExpiredWebhookEventDataProductCart,
        CheckoutSessionExpiredWebhookEventDataProductCartFromRaw
    >)
)]
public sealed record class CheckoutSessionExpiredWebhookEventDataProductCart : JsonModel
{
    public required string ProductID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("product_id");
        }
        init { this._rawData.Set("product_id", value); }
    }

    public required int Quantity
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("quantity");
        }
        init { this._rawData.Set("quantity", value); }
    }

    /// <summary>
    /// The amount that the merchant set for a pay-what-you-want product.
    /// </summary>
    public int? Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.ProductID;
        _ = this.Quantity;
        _ = this.Amount;
    }

    public CheckoutSessionExpiredWebhookEventDataProductCart() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionExpiredWebhookEventDataProductCart(
        CheckoutSessionExpiredWebhookEventDataProductCart checkoutSessionExpiredWebhookEventDataProductCart
    )
        : base(checkoutSessionExpiredWebhookEventDataProductCart) { }
#pragma warning restore CS8618

    public CheckoutSessionExpiredWebhookEventDataProductCart(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionExpiredWebhookEventDataProductCart(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionExpiredWebhookEventDataProductCartFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionExpiredWebhookEventDataProductCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionExpiredWebhookEventDataProductCartFromRaw
    : IFromRawJson<CheckoutSessionExpiredWebhookEventDataProductCart>
{
    /// <inheritdoc/>
    public CheckoutSessionExpiredWebhookEventDataProductCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionExpiredWebhookEventDataProductCart.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(CheckoutSessionExpiredWebhookEventDataSessionTypeConverter))]
public enum CheckoutSessionExpiredWebhookEventDataSessionType
{
    OneTime,
    Subscription,
}

sealed class CheckoutSessionExpiredWebhookEventDataSessionTypeConverter
    : JsonConverter<CheckoutSessionExpiredWebhookEventDataSessionType>
{
    public override CheckoutSessionExpiredWebhookEventDataSessionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "one_time" => CheckoutSessionExpiredWebhookEventDataSessionType.OneTime,
            "subscription" => CheckoutSessionExpiredWebhookEventDataSessionType.Subscription,
            _ => (CheckoutSessionExpiredWebhookEventDataSessionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionExpiredWebhookEventDataSessionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionExpiredWebhookEventDataSessionType.OneTime => "one_time",
                CheckoutSessionExpiredWebhookEventDataSessionType.Subscription => "subscription",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The state of a checkout session for a webhook.
/// </summary>
[JsonConverter(typeof(CheckoutSessionExpiredWebhookEventDataStatusConverter))]
public enum CheckoutSessionExpiredWebhookEventDataStatus
{
    Open,
    Paid,
    Expired,
}

sealed class CheckoutSessionExpiredWebhookEventDataStatusConverter
    : JsonConverter<CheckoutSessionExpiredWebhookEventDataStatus>
{
    public override CheckoutSessionExpiredWebhookEventDataStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "open" => CheckoutSessionExpiredWebhookEventDataStatus.Open,
            "paid" => CheckoutSessionExpiredWebhookEventDataStatus.Paid,
            "expired" => CheckoutSessionExpiredWebhookEventDataStatus.Expired,
            _ => (CheckoutSessionExpiredWebhookEventDataStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionExpiredWebhookEventDataStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionExpiredWebhookEventDataStatus.Open => "open",
                CheckoutSessionExpiredWebhookEventDataStatus.Paid => "paid",
                CheckoutSessionExpiredWebhookEventDataStatus.Expired => "expired",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
