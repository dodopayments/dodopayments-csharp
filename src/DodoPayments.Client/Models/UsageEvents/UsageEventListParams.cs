using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net.Http;
using System.Text.Json;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.UsageEvents;

/// <summary>
/// Fetch events from your account with powerful filtering capabilities. This endpoint
/// is ideal for: - Debugging event ingestion issues - Analyzing customer usage patterns
/// - Building custom analytics dashboards - Auditing billing-related events
///
/// <para>## Filtering Options: - **Customer filtering**: Filter by specific customer
/// ID - **Event name filtering**: Filter by event type/name - **Meter-based filtering**:
/// Use a meter ID to apply the meter's event name and filter criteria automatically
/// - **Time range filtering**: Filter events within a specific date range. With
/// no `start`, the endpoint returns the events of the 30 days before `end` - **Pagination**:
/// Navigate through large result sets</para>
///
/// <para>## Meter Integration: When using `meter_id`, the endpoint automatically
/// applies: - The meter's configured `event_name` filter - The meter's custom filter
/// criteria (if any) - If you also provide `event_name`, it must match the meter's
/// event name</para>
///
/// <para>## Example Queries: - Get all events for a customer: `?customer_id=cus_abc123`
/// - Get API request events: `?event_name=api_request` - Get events from last 24
/// hours: `?start=2024-01-14T10:30:00Z&amp;end=2024-01-15T10:30:00Z` - Get events
/// with meter filtering: `?meter_id=mtr_xyz789` - Paginate results: `?page_size=50&amp;page_number=2`</para>
///
/// <para>NOTE: Do not inherit from this type outside the SDK unless you're okay with
/// breaking changes in non-major versions. We may add new methods in the future that
/// cause existing derived classes to break.</para>
/// </summary>
public record class UsageEventListParams : ParamsBase
{
    /// <summary>
    /// Filter events by customer ID
    /// </summary>
    public string? CustomerID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("customer_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("customer_id", value);
        }
    }

    /// <summary>
    /// Filter events created before this timestamp (default: 5 minutes after now,
    /// the latest timestamp that ingestion accepts)
    /// </summary>
    public DateTimeOffset? End
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("end");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("end", value);
        }
    }

    /// <summary>
    /// Filter events by event name. If both event_name and meter_id are provided,
    /// they must match the meter's configured event_name
    /// </summary>
    public string? EventName
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("event_name");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("event_name", value);
        }
    }

    /// <summary>
    /// Filter events by meter ID. When provided, only events that match the meter's
    /// event_name and filter criteria will be returned
    /// </summary>
    public string? MeterID
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableClass<string>("meter_id");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("meter_id", value);
        }
    }

    /// <summary>
    /// Page number (0-based, default: 0)
    /// </summary>
    public int? PageNumber
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("page_number");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("page_number", value);
        }
    }

    /// <summary>
    /// Number of events to return per page (default: 10, max: 1000)
    /// </summary>
    public int? PageSize
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<int>("page_size");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("page_size", value);
        }
    }

    /// <summary>
    /// Filter events created after this timestamp (default: 30 days before `end`,
    /// or before 5 minutes after now when `end` is later)
    /// </summary>
    public DateTimeOffset? Start
    {
        get
        {
            this._rawQueryData.Freeze();
            return this._rawQueryData.GetNullableStruct<DateTimeOffset>("start");
        }
        init
        {
            if (value == null)
            {
                return;
            }

            this._rawQueryData.Set("start", value);
        }
    }

    public UsageEventListParams() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public UsageEventListParams(UsageEventListParams usageEventListParams)
        : base(usageEventListParams) { }
#pragma warning restore CS8618

    public UsageEventListParams(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    UsageEventListParams(
        FrozenDictionary<string, JsonElement> rawHeaderData,
        FrozenDictionary<string, JsonElement> rawQueryData
    )
    {
        this._rawHeaderData = new(rawHeaderData);
        this._rawQueryData = new(rawQueryData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="IFromRawJson{T}.FromRawUnchecked"/>
    public static UsageEventListParams FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawHeaderData,
        IReadOnlyDictionary<string, JsonElement> rawQueryData
    )
    {
        return new(
            FrozenDictionary.ToFrozenDictionary(rawHeaderData),
            FrozenDictionary.ToFrozenDictionary(rawQueryData)
        );
    }

    public override string ToString() =>
        JsonSerializer.Serialize(
            FriendlyJsonPrinter.PrintValue(
                new Dictionary<string, JsonElement>()
                {
                    ["HeaderData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawHeaderData.Freeze())
                    ),
                    ["QueryData"] = FriendlyJsonPrinter.PrintValue(
                        JsonSerializer.SerializeToElement(this._rawQueryData.Freeze())
                    ),
                }
            ),
            ModelBase.ToStringSerializerOptions
        );

    public virtual bool Equals(UsageEventListParams? other)
    {
        if (other == null)
        {
            return false;
        }
        return this._rawHeaderData.Equals(other._rawHeaderData)
            && this._rawQueryData.Equals(other._rawQueryData);
    }

    public override Uri Url(ClientOptions options)
    {
        return new UriBuilder(options.BaseUrl.ToString().TrimEnd('/') + "/events")
        {
            Query = this.QueryString(options),
        }.Uri;
    }

    internal override void AddHeadersToRequest(HttpRequestMessage request, ClientOptions options)
    {
        ParamsBase.AddDefaultHeaders(request, options);
        foreach (var item in this.RawHeaderData)
        {
            ParamsBase.AddHeaderElementToRequest(request, item.Key, item.Value);
        }
    }

    public override int GetHashCode()
    {
        return 0;
    }
}
