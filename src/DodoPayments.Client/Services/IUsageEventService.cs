using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UsageEvents;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IUsageEventService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IUsageEventServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUsageEventService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Fetch detailed information about a single event using its unique event ID. This
    /// endpoint is useful for: - Debugging specific event ingestion issues - Retrieving
    /// event details for customer support - Validating that events were processed
    /// correctly - Getting the complete metadata for an event
    ///
    /// <para>## Event ID Format: The event ID should be the same value that was
    /// provided during event ingestion via the `/events/ingest` endpoint. Event IDs are
    /// case-sensitive and must match exactly.</para>
    ///
    /// <para>## Response Details: The response includes all event data including: -
    /// Complete metadata key-value pairs - Original timestamp (preserved from
    /// ingestion) - Customer and business association - Event name and processing
    /// information</para>
    ///
    /// <para>## Example Usage: ```text GET /events/api_call_12345 ```</para>
    /// </summary>
    Task<Event> Retrieve(
        UsageEventRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UsageEventRetrieveParams, CancellationToken)"/>
    Task<Event> Retrieve(
        string eventID,
        UsageEventRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Fetch events from your account with powerful filtering capabilities. This
    /// endpoint is ideal for: - Debugging event ingestion issues - Analyzing customer
    /// usage patterns - Building custom analytics dashboards - Auditing billing-related
    /// events
    ///
    /// <para>## Filtering Options: - **Customer filtering**: Filter by specific
    /// customer ID - **Event name filtering**: Filter by event type/name -
    /// **Meter-based filtering**: Use a meter ID to apply the meter's event name and
    /// filter criteria automatically - **Time range filtering**: Filter events within a
    /// specific date range. With no `start`, the endpoint returns the events of the 30
    /// days before `end` - **Pagination**: Navigate through large result sets</para>
    ///
    /// <para>## Meter Integration: When using `meter_id`, the endpoint automatically
    /// applies: - The meter's configured `event_name` filter - The meter's custom
    /// filter criteria (if any) - If you also provide `event_name`, it must match the
    /// meter's event name</para>
    ///
    /// <para>## Example Queries: - Get all events for a customer:
    /// `?customer_id=cus_abc123` - Get API request events: `?event_name=api_request` -
    /// Get events from last 24 hours:
    /// `?start=2024-01-14T10:30:00Z&amp;end=2024-01-15T10:30:00Z` - Get events with meter
    /// filtering: `?meter_id=mtr_xyz789` - Paginate results:
    /// `?page_size=50&amp;page_number=2`</para>
    /// </summary>
    Task<UsageEventListPage> List(
        UsageEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// This endpoint allows you to ingest custom events that can be used for: -
    /// Usage-based billing and metering - Analytics and reporting - Customer behavior
    /// tracking
    ///
    /// <para>## Important Notes: - **Duplicate Prevention**:   - Duplicate `event_id`
    /// values within the same request are rejected (entire request fails)   -
    /// Subsequent requests with existing `event_id` values are ignored (idempotent
    /// behavior) - **Rate Limiting**: Maximum 1000 events per request - **Time
    /// Validation**: Events with timestamps older than 1 hour or more than 5 minutes in
    /// the future will be rejected - **Metadata Limits**: Maximum 50 key-value pairs
    /// per event, keys max 100 chars, values max 500 chars</para>
    ///
    /// <para>## Example Usage: ```json {   "events": [     {       "event_id":
    /// "api_call_12345",       "customer_id": "cus_abc123",       "event_name":
    /// "api_request",       "timestamp": "2024-01-15T10:30:00Z",       "metadata": {
    ///
    ///   "endpoint": "/api/v1/users",         "method": "GET",         "tokens_used":
    /// "150"       }     }   ] } ```</para>
    /// </summary>
    Task<UsageEventIngestResponse> Ingest(
        UsageEventIngestParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IUsageEventService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IUsageEventServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUsageEventServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /events/{event_id}</c>, but is otherwise the
    /// same as <see cref="IUsageEventService.Retrieve(UsageEventRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Event>> Retrieve(
        UsageEventRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UsageEventRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Event>> Retrieve(
        string eventID,
        UsageEventRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /events</c>, but is otherwise the
    /// same as <see cref="IUsageEventService.List(UsageEventListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UsageEventListPage>> List(
        UsageEventListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /events/ingest</c>, but is otherwise the
    /// same as <see cref="IUsageEventService.Ingest(UsageEventIngestParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UsageEventIngestResponse>> Ingest(
        UsageEventIngestParams parameters,
        CancellationToken cancellationToken = default
    );
}
