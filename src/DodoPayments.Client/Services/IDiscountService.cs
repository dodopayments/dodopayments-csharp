using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Discounts;
using Discounts = DodoPayments.Client.Services.Discounts;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IDiscountService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IDiscountServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDiscountService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Discounts::ICustomerService Customers { get; }

    /// <summary>
    /// POST /discounts If `code` is omitted or empty, a random 16-char uppercase code
    /// is generated.
    /// </summary>
    Task<Discount> Create(
        DiscountCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// GET /discounts/{discount_id}
    /// </summary>
    Task<Discount> Retrieve(
        DiscountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DiscountRetrieveParams, CancellationToken)"/>
    Task<Discount> Retrieve(
        string discountID,
        DiscountRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// PATCH /discounts/{discount_id}
    /// </summary>
    Task<Discount> Update(
        DiscountUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DiscountUpdateParams, CancellationToken)"/>
    Task<Discount> Update(
        string discountID,
        DiscountUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// GET /discounts
    /// </summary>
    Task<DiscountListPage> List(
        DiscountListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// DELETE /discounts/{discount_id}
    /// </summary>
    Task Delete(DiscountDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(DiscountDeleteParams, CancellationToken)"/>
    Task Delete(
        string discountID,
        DiscountDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Validate and fetch a discount by its code name (e.g., "SAVE20"). This allows
    /// real-time validation directly against the API using the human-readable discount
    /// code instead of requiring the internal discount_id.
    /// </summary>
    Task<Discount> RetrieveByCode(
        DiscountRetrieveByCodeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveByCode(DiscountRetrieveByCodeParams, CancellationToken)"/>
    Task<Discount> RetrieveByCode(
        string code,
        DiscountRetrieveByCodeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// GET /discounts/{discount_id}/reservations
    /// </summary>
    Task<DiscountRetrieveReservationsResponse> RetrieveReservations(
        DiscountRetrieveReservationsParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveReservations(DiscountRetrieveReservationsParams, CancellationToken)"/>
    Task<DiscountRetrieveReservationsResponse> RetrieveReservations(
        string discountID,
        DiscountRetrieveReservationsParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IDiscountService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IDiscountServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IDiscountServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    Discounts::ICustomerServiceWithRawResponse Customers { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /discounts</c>, but is otherwise the
    /// same as <see cref="IDiscountService.Create(DiscountCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Discount>> Create(
        DiscountCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /discounts/{discount_id}</c>, but is otherwise the
    /// same as <see cref="IDiscountService.Retrieve(DiscountRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Discount>> Retrieve(
        DiscountRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(DiscountRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Discount>> Retrieve(
        string discountID,
        DiscountRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /discounts/{discount_id}</c>, but is otherwise the
    /// same as <see cref="IDiscountService.Update(DiscountUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Discount>> Update(
        DiscountUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(DiscountUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Discount>> Update(
        string discountID,
        DiscountUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /discounts</c>, but is otherwise the
    /// same as <see cref="IDiscountService.List(DiscountListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DiscountListPage>> List(
        DiscountListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /discounts/{discount_id}</c>, but is otherwise the
    /// same as <see cref="IDiscountService.Delete(DiscountDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        DiscountDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(DiscountDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string discountID,
        DiscountDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /discounts/code/{code}</c>, but is otherwise the
    /// same as <see cref="IDiscountService.RetrieveByCode(DiscountRetrieveByCodeParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Discount>> RetrieveByCode(
        DiscountRetrieveByCodeParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveByCode(DiscountRetrieveByCodeParams, CancellationToken)"/>
    Task<HttpResponse<Discount>> RetrieveByCode(
        string code,
        DiscountRetrieveByCodeParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /discounts/{discount_id}/reservations</c>, but is otherwise the
    /// same as <see cref="IDiscountService.RetrieveReservations(DiscountRetrieveReservationsParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<DiscountRetrieveReservationsResponse>> RetrieveReservations(
        DiscountRetrieveReservationsParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveReservations(DiscountRetrieveReservationsParams, CancellationToken)"/>
    Task<HttpResponse<DiscountRetrieveReservationsResponse>> RetrieveReservations(
        string discountID,
        DiscountRetrieveReservationsParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
