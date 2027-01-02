using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Discounts.Customers;

namespace DodoPayments.Client.Services.Discounts;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ICustomerServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICustomerService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// GET /discounts/{discount_id}/customers
    /// </summary>
    Task<CustomerListPage> List(
        CustomerListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CustomerListParams, CancellationToken)"/>
    Task<CustomerListPage> List(
        string discountID,
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Idempotently attaches customers to a discount's allowlist (backs
    /// `customer_eligibility = 'specific'`). All `customer_ids` must already exist in
    /// the caller's business; unknown/foreign ids reject the whole request with 422.
    /// </summary>
    Task<CustomerAttachResponse> Attach(
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Attach(CustomerAttachParams, CancellationToken)"/>
    Task<CustomerAttachResponse> Attach(
        string discountID,
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// DELETE /discounts/{discount_id}/customers/{customer_id}
    /// </summary>
    Task Detach(CustomerDetachParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Detach(CustomerDetachParams, CancellationToken)"/>
    Task Detach(
        string customerID,
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ICustomerService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ICustomerServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ICustomerServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /discounts/{discount_id}/customers</c>, but is otherwise the
    /// same as <see cref="ICustomerService.List(CustomerListParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerListPage>> List(
        CustomerListParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="List(CustomerListParams, CancellationToken)"/>
    Task<HttpResponse<CustomerListPage>> List(
        string discountID,
        CustomerListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /discounts/{discount_id}/customers</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Attach(CustomerAttachParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<CustomerAttachResponse>> Attach(
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Attach(CustomerAttachParams, CancellationToken)"/>
    Task<HttpResponse<CustomerAttachResponse>> Attach(
        string discountID,
        CustomerAttachParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /discounts/{discount_id}/customers/{customer_id}</c>, but is otherwise the
    /// same as <see cref="ICustomerService.Detach(CustomerDetachParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Detach(
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Detach(CustomerDetachParams, CancellationToken)"/>
    Task<HttpResponse> Detach(
        string customerID,
        CustomerDetachParams parameters,
        CancellationToken cancellationToken = default
    );
}
