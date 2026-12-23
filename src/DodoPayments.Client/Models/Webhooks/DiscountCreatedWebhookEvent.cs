using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Discounts;
using DodoPayments.Client.Models.Misc;

namespace DodoPayments.Client.Models.Webhooks;

[JsonConverter(
    typeof(JsonModelConverter<DiscountCreatedWebhookEvent, DiscountCreatedWebhookEventFromRaw>)
)]
public sealed record class DiscountCreatedWebhookEvent : JsonModel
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
    /// A discount, with `deleted_at`. A deleted discount still loads.
    /// </summary>
    public required DiscountCreatedWebhookEventData Data
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<DiscountCreatedWebhookEventData>("data");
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
                JsonSerializer.SerializeToElement("discount.created")
            )
        )
        {
            throw new DodoPaymentsInvalidDataException("Invalid value given for constant");
        }
    }

    public DiscountCreatedWebhookEvent()
    {
        this.Type = JsonSerializer.SerializeToElement("discount.created");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountCreatedWebhookEvent(DiscountCreatedWebhookEvent discountCreatedWebhookEvent)
        : base(discountCreatedWebhookEvent) { }
#pragma warning restore CS8618

    public DiscountCreatedWebhookEvent(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);

        this.Type = JsonSerializer.SerializeToElement("discount.created");
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountCreatedWebhookEvent(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountCreatedWebhookEventFromRaw.FromRawUnchecked"/>
    public static DiscountCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DiscountCreatedWebhookEventFromRaw : IFromRawJson<DiscountCreatedWebhookEvent>
{
    /// <inheritdoc/>
    public DiscountCreatedWebhookEvent FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DiscountCreatedWebhookEvent.FromRawUnchecked(rawData);
}

/// <summary>
/// A discount, with `deleted_at`. A deleted discount still loads.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        DiscountCreatedWebhookEventData,
        DiscountCreatedWebhookEventDataFromRaw
    >)
)]
public sealed record class DiscountCreatedWebhookEventData : JsonModel
{
    /// <summary>
    /// The discount amount in **basis points** (e.g., 540 =&gt; 5.4%).
    /// </summary>
    public required int Amount
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("amount");
        }
        init { this._rawData.Set("amount", value); }
    }

    /// <summary>
    /// The business this discount belongs to.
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
    /// The discount code (up to 16 chars).
    /// </summary>
    public required string Code
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("code");
        }
        init { this._rawData.Set("code", value); }
    }

    /// <summary>
    /// Timestamp when the discount is created
    /// </summary>
    public required DateTimeOffset CreatedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("created_at");
        }
        init { this._rawData.Set("created_at", value); }
    }

    /// <summary>
    /// Who may redeem this discount code.
    /// </summary>
    public required ApiEnum<string, DiscountCustomerEligibility> CustomerEligibility
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DiscountCustomerEligibility>>(
                "customer_eligibility"
            );
        }
        init { this._rawData.Set("customer_eligibility", value); }
    }

    /// <summary>
    /// The unique discount ID
    /// </summary>
    public required string DiscountID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("discount_id");
        }
        init { this._rawData.Set("discount_id", value); }
    }

    /// <summary>
    /// Arbitrary key-value metadata. Values can be string, integer, number, or boolean.
    /// </summary>
    public required IReadOnlyDictionary<string, MetadataItem> Metadata
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<FrozenDictionary<string, MetadataItem>>(
                "metadata"
            );
        }
        init
        {
            this._rawData.Set<FrozenDictionary<string, MetadataItem>>(
                "metadata",
                FrozenDictionary.ToFrozenDictionary(value)
            );
        }
    }

    /// <summary>
    /// Whether this discount should be preserved when a subscription changes plans.
    /// Default: false (discount is removed on plan change)
    /// </summary>
    public required bool PreserveOnPlanChange
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("preserve_on_plan_change");
        }
        init { this._rawData.Set("preserve_on_plan_change", value); }
    }

    /// <summary>
    /// The product IDs and the add-on IDs that this discount covers. Empty covers
    /// all items.
    /// </summary>
    public required IReadOnlyList<string> RestrictedTo
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("restricted_to");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "restricted_to",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// How many times this discount has been used.
    /// </summary>
    public required int TimesUsed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("times_used");
        }
        init { this._rawData.Set("times_used", value); }
    }

    public required ApiEnum<string, DiscountType> Type
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, DiscountType>>("type");
        }
        init { this._rawData.Set("type", value); }
    }

    /// <summary>
    /// Per-currency options (flat deduction / percentage cap + minimum subtotal).
    /// Empty for discounts without any configured currency options.
    /// </summary>
    public IReadOnlyList<DiscountCurrencyOption>? CurrencyOptions
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<DiscountCurrencyOption>>(
                "currency_options"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<DiscountCurrencyOption>?>(
                "currency_options",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Optional date/time after which discount is expired.
    /// </summary>
    public DateTimeOffset? ExpiresAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("expires_at");
        }
        init { this._rawData.Set("expires_at", value); }
    }

    /// <summary>
    /// Name for the Discount
    /// </summary>
    public string? Name
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("name");
        }
        init { this._rawData.Set("name", value); }
    }

    /// <summary>
    /// Maximum number of times a single customer may redeem this discount, if any.
    /// </summary>
    public int? PerCustomerUsageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("per_customer_usage_limit");
        }
        init { this._rawData.Set("per_customer_usage_limit", value); }
    }

    /// <summary>
    /// Optional date/time before which the discount is not yet active. NULL = active immediately.
    /// </summary>
    public DateTimeOffset? StartsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("starts_at");
        }
        init { this._rawData.Set("starts_at", value); }
    }

    /// <summary>
    /// Number of subscription billing cycles this discount is valid for. If not
    /// provided, the discount will be applied indefinitely to all recurring payments
    /// related to the subscription.
    /// </summary>
    public int? SubscriptionCycles
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("subscription_cycles");
        }
        init { this._rawData.Set("subscription_cycles", value); }
    }

    /// <summary>
    /// The number of uses that unpaid payments and open invoices hold now. A held
    /// use counts against `usage_limit` until its payment closes or the hold expires.
    /// The discount routes fill it.
    /// </summary>
    public int? TimesReserved
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("times_reserved");
        }
        init { this._rawData.Set("times_reserved", value); }
    }

    /// <summary>
    /// Usage limit for this discount, if any.
    /// </summary>
    public int? UsageLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<int>("usage_limit");
        }
        init { this._rawData.Set("usage_limit", value); }
    }

    /// <summary>
    /// The time when the merchant deleted the discount. Null for a live discount.
    /// </summary>
    public DateTimeOffset? DeletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("deleted_at");
        }
        init { this._rawData.Set("deleted_at", value); }
    }

    public static implicit operator Discount(
        DiscountCreatedWebhookEventData discountCreatedWebhookEventData
    ) =>
        new()
        {
            Amount = discountCreatedWebhookEventData.Amount,
            BusinessID = discountCreatedWebhookEventData.BusinessID,
            Code = discountCreatedWebhookEventData.Code,
            CreatedAt = discountCreatedWebhookEventData.CreatedAt,
            CustomerEligibility = discountCreatedWebhookEventData.CustomerEligibility,
            DiscountID = discountCreatedWebhookEventData.DiscountID,
            Metadata = discountCreatedWebhookEventData.Metadata,
            PreserveOnPlanChange = discountCreatedWebhookEventData.PreserveOnPlanChange,
            RestrictedTo = discountCreatedWebhookEventData.RestrictedTo,
            TimesUsed = discountCreatedWebhookEventData.TimesUsed,
            Type = discountCreatedWebhookEventData.Type,
            CurrencyOptions = discountCreatedWebhookEventData.CurrencyOptions,
            ExpiresAt = discountCreatedWebhookEventData.ExpiresAt,
            Name = discountCreatedWebhookEventData.Name,
            PerCustomerUsageLimit = discountCreatedWebhookEventData.PerCustomerUsageLimit,
            StartsAt = discountCreatedWebhookEventData.StartsAt,
            SubscriptionCycles = discountCreatedWebhookEventData.SubscriptionCycles,
            TimesReserved = discountCreatedWebhookEventData.TimesReserved,
            UsageLimit = discountCreatedWebhookEventData.UsageLimit,
        };

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Amount;
        _ = this.BusinessID;
        _ = this.Code;
        _ = this.CreatedAt;
        this.CustomerEligibility.Validate();
        _ = this.DiscountID;
        foreach (var item in this.Metadata.Values)
        {
            item.Validate();
        }
        _ = this.PreserveOnPlanChange;
        _ = this.RestrictedTo;
        _ = this.TimesUsed;
        this.Type.Validate();
        foreach (var item in this.CurrencyOptions ?? [])
        {
            item.Validate();
        }
        _ = this.ExpiresAt;
        _ = this.Name;
        _ = this.PerCustomerUsageLimit;
        _ = this.StartsAt;
        _ = this.SubscriptionCycles;
        _ = this.TimesReserved;
        _ = this.UsageLimit;
        _ = this.DeletedAt;
    }

    public DiscountCreatedWebhookEventData() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public DiscountCreatedWebhookEventData(
        DiscountCreatedWebhookEventData discountCreatedWebhookEventData
    )
        : base(discountCreatedWebhookEventData) { }
#pragma warning restore CS8618

    public DiscountCreatedWebhookEventData(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    DiscountCreatedWebhookEventData(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DiscountCreatedWebhookEventDataFromRaw.FromRawUnchecked"/>
    public static DiscountCreatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DiscountCreatedWebhookEventDataFromRaw : IFromRawJson<DiscountCreatedWebhookEventData>
{
    /// <inheritdoc/>
    public DiscountCreatedWebhookEventData FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => DiscountCreatedWebhookEventData.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<IntersectionMember1, IntersectionMember1FromRaw>))]
public sealed record class IntersectionMember1 : JsonModel
{
    /// <summary>
    /// The time when the merchant deleted the discount. Null for a live discount.
    /// </summary>
    public DateTimeOffset? DeletedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("deleted_at");
        }
        init { this._rawData.Set("deleted_at", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.DeletedAt;
    }

    public IntersectionMember1() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public IntersectionMember1(IntersectionMember1 intersectionMember1)
        : base(intersectionMember1) { }
#pragma warning restore CS8618

    public IntersectionMember1(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    IntersectionMember1(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IntersectionMember1FromRaw.FromRawUnchecked"/>
    public static IntersectionMember1 FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class IntersectionMember1FromRaw : IFromRawJson<IntersectionMember1>
{
    /// <inheritdoc/>
    public IntersectionMember1 FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        IntersectionMember1.FromRawUnchecked(rawData);
}
