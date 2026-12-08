using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Brands.Policies;

namespace DodoPayments.Client.Services.Brands;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IPolicyService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IPolicyServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPolicyService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Get the current policy links of a brand.
    /// </summary>
    Task<BrandPolicies> Retrieve(
        PolicyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(PolicyRetrieveParams, CancellationToken)"/>
    Task<BrandPolicies> Retrieve(
        string id,
        PolicyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Add a version of the policy links of a brand. The checkout shows these links
    /// when the session has `require_terms_acceptance`. A request equal to the current
    /// links adds no version.
    /// </summary>
    Task<BrandPolicies> Update(
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PolicyUpdateParams, CancellationToken)"/>
    Task<BrandPolicies> Update(
        string id,
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IPolicyService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IPolicyServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IPolicyServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /brands/{id}/policies</c>, but is otherwise the
    /// same as <see cref="IPolicyService.Retrieve(PolicyRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BrandPolicies>> Retrieve(
        PolicyRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(PolicyRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<BrandPolicies>> Retrieve(
        string id,
        PolicyRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /brands/{id}/policies</c>, but is otherwise the
    /// same as <see cref="IPolicyService.Update(PolicyUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BrandPolicies>> Update(
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(PolicyUpdateParams, CancellationToken)"/>
    Task<HttpResponse<BrandPolicies>> Update(
        string id,
        PolicyUpdateParams parameters,
        CancellationToken cancellationToken = default
    );
}
