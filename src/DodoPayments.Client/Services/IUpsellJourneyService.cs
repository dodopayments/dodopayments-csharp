using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellJourneys;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IUpsellJourneyService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IUpsellJourneyServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUpsellJourneyService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Gives the offers that a customer got after a first payment, with the payments of
    /// each offer.
    /// </summary>
    Task<UpsellJourney> Retrieve(
        UpsellJourneyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UpsellJourneyRetrieveParams, CancellationToken)"/>
    Task<UpsellJourney> Retrieve(
        string id,
        UpsellJourneyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IUpsellJourneyService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IUpsellJourneyServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUpsellJourneyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /upsell-journeys/{id}</c>, but is otherwise the
    /// same as <see cref="IUpsellJourneyService.Retrieve(UpsellJourneyRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellJourney>> Retrieve(
        UpsellJourneyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UpsellJourneyRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<UpsellJourney>> Retrieve(
        string id,
        UpsellJourneyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
