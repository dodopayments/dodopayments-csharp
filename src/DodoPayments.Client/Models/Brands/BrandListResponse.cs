using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;

namespace DodoPayments.Client.Models.Brands;

[JsonConverter(typeof(JsonModelConverter<BrandListResponse, BrandListResponseFromRaw>))]
public sealed record class BrandListResponse : JsonModel
{
    /// <summary>
    /// List of brands for this business
    /// </summary>
    public required IReadOnlyList<Brand> Items
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Brand>>("items");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Brand>>(
                "items",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// The active website domains of the business, the oldest first. The `brand_id`
    /// of each domain is its brand, and the business id is the primary brand. The
    /// response does not have this field while website approval is not available.
    /// </summary>
    public IReadOnlyList<WebsiteDomain>? WebsiteDomains
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<ImmutableArray<WebsiteDomain>>(
                "website_domains"
            );
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawData.Set<ImmutableArray<WebsiteDomain>?>(
                "website_domains",
                value == null ? null : ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Items)
        {
            item.Validate();
        }
        foreach (var item in this.WebsiteDomains ?? [])
        {
            item.Validate();
        }
    }

    public BrandListResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public BrandListResponse(BrandListResponse brandListResponse)
        : base(brandListResponse) { }
#pragma warning restore CS8618

    public BrandListResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    BrandListResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="BrandListResponseFromRaw.FromRawUnchecked"/>
    public static BrandListResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }

    [SetsRequiredMembers]
    public BrandListResponse(IReadOnlyList<Brand> items)
        : this()
    {
        this.Items = items;
    }
}

class BrandListResponseFromRaw : IFromRawJson<BrandListResponse>
{
    /// <inheritdoc/>
    public BrandListResponse FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        BrandListResponse.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<WebsiteDomain, WebsiteDomainFromRaw>))]
public sealed record class WebsiteDomain : JsonModel
{
    /// <summary>
    /// False when the reviewer failed the domain with no appeal.
    /// </summary>
    public required bool AppealAllowed
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("appeal_allowed");
        }
        init { this._rawData.Set("appeal_allowed", value); }
    }

    /// <summary>
    /// The brand of the domain. The business id is the primary brand.
    /// </summary>
    public required string BrandID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("brand_id");
        }
        init { this._rawData.Set("brand_id", value); }
    }

    /// <summary>
    /// True when the merchant can send an appeal now. A domain gets one appeal.
    /// </summary>
    public required bool CanAppeal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("can_appeal");
        }
        init { this._rawData.Set("can_appeal", value); }
    }

    /// <summary>
    /// True when the reviewer lets the merchant change this on hold or failed domain
    /// and submit it again. The merchant deletes it and adds the changed domain,
    /// which gets a new review.
    /// </summary>
    public required bool CanResubmit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("can_resubmit");
        }
        init { this._rawData.Set("can_resubmit", value); }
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

    /// <summary>
    /// The normalized name, for example `cakecoco.com`.
    /// </summary>
    public required string DomainName
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("domain_name");
        }
        init { this._rawData.Set("domain_name", value); }
    }

    /// <summary>
    /// True when a shared host, for example `vercel.app`, gives the domain. The
    /// approval applies only to this host.
    /// </summary>
    public required bool SharedHost
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<bool>("shared_host");
        }
        init { this._rawData.Set("shared_host", value); }
    }

    /// <summary>
    /// The review state of a website domain. The order matches the Postgres enum.
    /// </summary>
    public required ApiEnum<string, Status> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, Status>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// The pages that the merchant sent, the oldest first, for example `https://cakecoco.com/pricing`.
    /// The review is for the full host. Empty for a domain that Dodo Payments found
    /// in earlier payments, and for a domain that is older than this field.
    /// </summary>
    public required IReadOnlyList<string> SubmittedUrls
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<string>>("submitted_urls");
        }
        init
        {
            this._rawData.Set<ImmutableArray<string>>(
                "submitted_urls",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    public required string WebsiteDomainID
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("website_domain_id");
        }
        init { this._rawData.Set("website_domain_id", value); }
    }

    /// <summary>
    /// The last appeal of the domain. Null when the domain has no appeal, and after
    /// a reviewer reopened the domain.
    /// </summary>
    public Appeal? Appeal
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<Appeal>("appeal");
        }
        init { this._rawData.Set("appeal", value); }
    }

    /// <summary>
    /// The reason of a failed review.
    /// </summary>
    public string? FailureReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("failure_reason");
        }
        init { this._rawData.Set("failure_reason", value); }
    }

    /// <summary>
    /// The reason of an on hold domain. The merchant answers the request for information.
    /// </summary>
    public string? HoldReason
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("hold_reason");
        }
        init { this._rawData.Set("hold_reason", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.AppealAllowed;
        _ = this.BrandID;
        _ = this.CanAppeal;
        _ = this.CanResubmit;
        _ = this.CreatedAt;
        _ = this.DomainName;
        _ = this.SharedHost;
        this.Status.Validate();
        _ = this.SubmittedUrls;
        _ = this.WebsiteDomainID;
        this.Appeal?.Validate();
        _ = this.FailureReason;
        _ = this.HoldReason;
    }

    public WebsiteDomain() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public WebsiteDomain(WebsiteDomain websiteDomain)
        : base(websiteDomain) { }
#pragma warning restore CS8618

    public WebsiteDomain(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    WebsiteDomain(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="WebsiteDomainFromRaw.FromRawUnchecked"/>
    public static WebsiteDomain FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class WebsiteDomainFromRaw : IFromRawJson<WebsiteDomain>
{
    /// <inheritdoc/>
    public WebsiteDomain FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        WebsiteDomain.FromRawUnchecked(rawData);
}

/// <summary>
/// The review state of a website domain. The order matches the Postgres enum.
/// </summary>
[JsonConverter(typeof(StatusConverter))]
public enum Status
{
    Draft,
    UnderReview,
    OnHold,
    Approved,
    Failed,
}

sealed class StatusConverter : JsonConverter<Status>
{
    public override Status Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "draft" => Status.Draft,
            "under_review" => Status.UnderReview,
            "on_hold" => Status.OnHold,
            "approved" => Status.Approved,
            "failed" => Status.Failed,
            _ => (Status)(-1),
        };
    }

    public override void Write(Utf8JsonWriter writer, Status value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                Status.Draft => "draft",
                Status.UnderReview => "under_review",
                Status.OnHold => "on_hold",
                Status.Approved => "approved",
                Status.Failed => "failed",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}

/// <summary>
/// The last appeal of the domain. Null when the domain has no appeal, and after a
/// reviewer reopened the domain.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<Appeal, AppealFromRaw>))]
public sealed record class Appeal : JsonModel
{
    /// <summary>
    /// What the merchant changed after the failed review.
    /// </summary>
    public required string Note
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("note");
        }
        init { this._rawData.Set("note", value); }
    }

    public required DateTimeOffset SentAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("sent_at");
        }
        init { this._rawData.Set("sent_at", value); }
    }

    public required ApiEnum<string, AppealStatus> Status
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<ApiEnum<string, AppealStatus>>("status");
        }
        init { this._rawData.Set("status", value); }
    }

    /// <summary>
    /// Null while the appeal waits for a review.
    /// </summary>
    public DateTimeOffset? DecidedAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableStruct<DateTimeOffset>("decided_at");
        }
        init { this._rawData.Set("decided_at", value); }
    }

    /// <summary>
    /// A page of the domain that shows the change.
    /// </summary>
    public string? Url
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<string>("url");
        }
        init { this._rawData.Set("url", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Note;
        _ = this.SentAt;
        this.Status.Validate();
        _ = this.DecidedAt;
        _ = this.Url;
    }

    public Appeal() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Appeal(Appeal appeal)
        : base(appeal) { }
#pragma warning restore CS8618

    public Appeal(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Appeal(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="AppealFromRaw.FromRawUnchecked"/>
    public static Appeal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class AppealFromRaw : IFromRawJson<Appeal>
{
    /// <inheritdoc/>
    public Appeal FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Appeal.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(AppealStatusConverter))]
public enum AppealStatus
{
    Pending,
    Approved,
    Rejected,
}

sealed class AppealStatusConverter : JsonConverter<AppealStatus>
{
    public override AppealStatus Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options
    )
    {
        return JsonSerializer.Deserialize<string>(ref reader, options) switch
        {
            "pending" => AppealStatus.Pending,
            "approved" => AppealStatus.Approved,
            "rejected" => AppealStatus.Rejected,
            _ => (AppealStatus)(-1),
        };
    }

    public override void Write(
        Utf8JsonWriter writer,
        AppealStatus value,
        JsonSerializerOptions options
    )
    {
        JsonSerializer.Serialize(
            writer,
            value switch
            {
                AppealStatus.Pending => "pending",
                AppealStatus.Approved => "approved",
                AppealStatus.Rejected => "rejected",
                _ => throw new DodoPaymentsInvalidDataException(
                    string.Format("Invalid value '{0}' in {1}", value, nameof(value))
                ),
            },
            options
        );
    }
}
