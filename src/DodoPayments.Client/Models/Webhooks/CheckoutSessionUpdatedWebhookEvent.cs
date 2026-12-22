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
        CheckoutSessionUpdatedWebhookEvent,
        CheckoutSessionUpdatedWebhookEventFromRaw
    >)
)]
public sealed record class CheckoutSessionUpdatedWebhookEvent : JsonModel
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
    public required CheckoutSessionUpdatedWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CheckoutSessionUpdatedWebhookEventData>("data");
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
                JsonSerializer.SerializeToElement("checkout_session.updated")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public CheckoutSessionUpdatedWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("checkout_session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionUpdatedWebhookEvent(
        CheckoutSessionUpdatedWebhookEvent checkoutSessionUpdatedWebhookEvent
    )
        : base(checkoutSessionUpdatedWebhookEvent) { }
#pragma warning restore CS8618

    public CheckoutSessionUpdatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("checkout_session.updated");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionUpdatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionUpdatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionUpdatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionUpdatedWebhookEventFromRaw : IFromRawJson<CheckoutSessionUpdatedWebhookEvent>
{
    /// <inheritdoc/>
    public CheckoutSessionUpdatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionUpdatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// The webhook payload of a checkout session. It has no phone number and no tax ID.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionUpdatedWebhookEventData,
        CheckoutSessionUpdatedWebhookEventDataFromRaw
    >)
)]
public sealed record class CheckoutSessionUpdatedWebhookEventData : JsonModel
{
    public required CheckoutSessionUpdatedWebhookEventDataBillingAddress BillingAddress
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<CheckoutSessionUpdatedWebhookEventDataBillingAddress>(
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
    public required ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataOrigin> Origin
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataOrigin>
            >("origin");
        }
        init { this._rawData.Set("origin", value); }
    }

    public required IReadOnlyList<CheckoutSessionUpdatedWebhookEventDataProductCart> ProductCart
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<
                ImmutableArray<CheckoutSessionUpdatedWebhookEventDataProductCart>
            >("product_cart");
        }
        init
        {
            this._rawData.Set<ImmutableArray<CheckoutSessionUpdatedWebhookEventDataProductCart>>(
                "product_cart",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataSessionType> SessionType
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataSessionType>
            >("session_type");
        }
        init { this._rawData.Set("session_type", value); }
    }

    /// <summary>
    /// The state of a checkout session for a webhook.
    /// </summary>
    public required ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<
                ApiEnum<string, CheckoutSessionUpdatedWebhookEventDataStatus>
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

    public CheckoutSessionUpdatedWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionUpdatedWebhookEventData(
        CheckoutSessionUpdatedWebhookEventData checkoutSessionUpdatedWebhookEventData
    )
        : base(checkoutSessionUpdatedWebhookEventData) { }
#pragma warning restore CS8618

    public CheckoutSessionUpdatedWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionUpdatedWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionUpdatedWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionUpdatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionUpdatedWebhookEventDataFromRaw
    : IFromRawJson<CheckoutSessionUpdatedWebhookEventData>
{
    /// <inheritdoc/>
    public CheckoutSessionUpdatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionUpdatedWebhookEventData.FromRawUnchecked(rawData);
}

[JsonConverter(
    typeof(JsonModelConverter<
        CheckoutSessionUpdatedWebhookEventDataBillingAddress,
        CheckoutSessionUpdatedWebhookEventDataBillingAddressFromRaw
    >)
)]
public sealed record class CheckoutSessionUpdatedWebhookEventDataBillingAddress : JsonModel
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

    public CheckoutSessionUpdatedWebhookEventDataBillingAddress() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionUpdatedWebhookEventDataBillingAddress(
        CheckoutSessionUpdatedWebhookEventDataBillingAddress checkoutSessionUpdatedWebhookEventDataBillingAddress
    )
        : base(checkoutSessionUpdatedWebhookEventDataBillingAddress) { }
#pragma warning restore CS8618

    public CheckoutSessionUpdatedWebhookEventDataBillingAddress(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionUpdatedWebhookEventDataBillingAddress(
        FrozenDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionUpdatedWebhookEventDataBillingAddressFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionUpdatedWebhookEventDataBillingAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionUpdatedWebhookEventDataBillingAddressFromRaw
    : IFromRawJson<CheckoutSessionUpdatedWebhookEventDataBillingAddress>
{
    /// <inheritdoc/>
    public CheckoutSessionUpdatedWebhookEventDataBillingAddress FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionUpdatedWebhookEventDataBillingAddress.FromRawUnchecked(rawData);
}

/// <summary>
/// The source of a checkout session.
/// </summary>
[JsonConverter(typeof(CheckoutSessionUpdatedWebhookEventDataOriginConverter))]
public enum CheckoutSessionUpdatedWebhookEventDataOrigin
{
    Merchant,
    Recovery,
    Dunning,
}

sealed class CheckoutSessionUpdatedWebhookEventDataOriginConverter
    : JsonConverter<CheckoutSessionUpdatedWebhookEventDataOrigin>
{
    public override CheckoutSessionUpdatedWebhookEventDataOrigin Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "merchant" => CheckoutSessionUpdatedWebhookEventDataOrigin.Merchant,
            "recovery" => CheckoutSessionUpdatedWebhookEventDataOrigin.Recovery,
            "dunning" => CheckoutSessionUpdatedWebhookEventDataOrigin.Dunning,
            _ => (CheckoutSessionUpdatedWebhookEventDataOrigin)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionUpdatedWebhookEventDataOrigin value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionUpdatedWebhookEventDataOrigin.Merchant => "merchant",
                CheckoutSessionUpdatedWebhookEventDataOrigin.Recovery => "recovery",
                CheckoutSessionUpdatedWebhookEventDataOrigin.Dunning => "dunning",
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
        CheckoutSessionUpdatedWebhookEventDataProductCart,
        CheckoutSessionUpdatedWebhookEventDataProductCartFromRaw
    >)
)]
public sealed record class CheckoutSessionUpdatedWebhookEventDataProductCart : JsonModel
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

    public CheckoutSessionUpdatedWebhookEventDataProductCart() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public CheckoutSessionUpdatedWebhookEventDataProductCart(
        CheckoutSessionUpdatedWebhookEventDataProductCart checkoutSessionUpdatedWebhookEventDataProductCart
    )
        : base(checkoutSessionUpdatedWebhookEventDataProductCart) { }
#pragma warning restore CS8618

    public CheckoutSessionUpdatedWebhookEventDataProductCart(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    CheckoutSessionUpdatedWebhookEventDataProductCart(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="CheckoutSessionUpdatedWebhookEventDataProductCartFromRaw.FromRawUnchecked"/>
    public static CheckoutSessionUpdatedWebhookEventDataProductCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class CheckoutSessionUpdatedWebhookEventDataProductCartFromRaw
    : IFromRawJson<CheckoutSessionUpdatedWebhookEventDataProductCart>
{
    /// <inheritdoc/>
    public CheckoutSessionUpdatedWebhookEventDataProductCart FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => CheckoutSessionUpdatedWebhookEventDataProductCart.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(CheckoutSessionUpdatedWebhookEventDataSessionTypeConverter))]
public enum CheckoutSessionUpdatedWebhookEventDataSessionType
{
    OneTime,
    Subscription,
}

sealed class CheckoutSessionUpdatedWebhookEventDataSessionTypeConverter
    : JsonConverter<CheckoutSessionUpdatedWebhookEventDataSessionType>
{
    public override CheckoutSessionUpdatedWebhookEventDataSessionType Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "one_time" => CheckoutSessionUpdatedWebhookEventDataSessionType.OneTime,
            "subscription" => CheckoutSessionUpdatedWebhookEventDataSessionType.Subscription,
            _ => (CheckoutSessionUpdatedWebhookEventDataSessionType)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionUpdatedWebhookEventDataSessionType value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionUpdatedWebhookEventDataSessionType.OneTime => "one_time",
                CheckoutSessionUpdatedWebhookEventDataSessionType.Subscription => "subscription",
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
[JsonConverter(typeof(CheckoutSessionUpdatedWebhookEventDataStatusConverter))]
public enum CheckoutSessionUpdatedWebhookEventDataStatus
{
    Open,
    Paid,
    Expired,
}

sealed class CheckoutSessionUpdatedWebhookEventDataStatusConverter
    : JsonConverter<CheckoutSessionUpdatedWebhookEventDataStatus>
{
    public override CheckoutSessionUpdatedWebhookEventDataStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "open" => CheckoutSessionUpdatedWebhookEventDataStatus.Open,
            "paid" => CheckoutSessionUpdatedWebhookEventDataStatus.Paid,
            "expired" => CheckoutSessionUpdatedWebhookEventDataStatus.Expired,
            _ => (CheckoutSessionUpdatedWebhookEventDataStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        CheckoutSessionUpdatedWebhookEventDataStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                CheckoutSessionUpdatedWebhookEventDataStatus.Open => "open",
                CheckoutSessionUpdatedWebhookEventDataStatus.Paid => "paid",
                CheckoutSessionUpdatedWebhookEventDataStatus.Expired => "expired",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
