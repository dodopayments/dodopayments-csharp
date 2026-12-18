using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.Brands;
using DodoPayments.Client.Services.Brands;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IBrandService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IBrandServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBrandService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IPolicyService Policies { get; }

    /// <summary>
    /// Sends a request to <c>post /brands</c>.
    /// </summary>
    Task<Brand> Create(
        BrandCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Thin handler just calls `get_brand` and wraps in `Json(...)`
    /// </summary>
    Task<Brand> Retrieve(
        BrandRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BrandRetrieveParams, CancellationToken)"/>
    Task<Brand> Retrieve(
        string id,
        BrandRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a request to <c>patch /brands/{id}</c>.
    /// </summary>
    Task<Brand> Update(BrandUpdateParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Update(BrandUpdateParams, CancellationToken)"/>
    Task<Brand> Update(
        string id,
        BrandUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a request to <c>get /brands</c>.
    /// </summary>
    Task<BrandListResponse> List(
        BrandListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archive a brand. Its products, live subscriptions, product collections, and
    /// active website domains move to the `move_products_to` brand. Archive is
    /// permanent.
    /// </summary>
    Task<BrandArchiveResponse> Archive(
        BrandArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BrandArchiveParams, CancellationToken)"/>
    Task<BrandArchiveResponse> Archive(
        string id,
        BrandArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Sends a request to <c>put /brands/{id}/images</c>.
    /// </summary>
    Task<BrandUpdateImagesResponse> UpdateImages(
        BrandUpdateImagesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateImages(BrandUpdateImagesParams, CancellationToken)"/>
    Task<BrandUpdateImagesResponse> UpdateImages(
        string id,
        BrandUpdateImagesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IBrandService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IBrandServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IBrandServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IPolicyServiceWithRawResponse Policies { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /brands</c>, but is otherwise the
    /// same as <see cref="IBrandService.Create(BrandCreateParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Brand>> Create(
        BrandCreateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /brands/{id}</c>, but is otherwise the
    /// same as <see cref="IBrandService.Retrieve(BrandRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Brand>> Retrieve(
        BrandRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(BrandRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<Brand>> Retrieve(
        string id,
        BrandRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /brands/{id}</c>, but is otherwise the
    /// same as <see cref="IBrandService.Update(BrandUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<Brand>> Update(
        BrandUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(BrandUpdateParams, CancellationToken)"/>
    Task<HttpResponse<Brand>> Update(
        string id,
        BrandUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /brands</c>, but is otherwise the
    /// same as <see cref="IBrandService.List(BrandListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BrandListResponse>> List(
        BrandListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /brands/{id}/archive</c>, but is otherwise the
    /// same as <see cref="IBrandService.Archive(BrandArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BrandArchiveResponse>> Archive(
        BrandArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(BrandArchiveParams, CancellationToken)"/>
    Task<HttpResponse<BrandArchiveResponse>> Archive(
        string id,
        BrandArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /brands/{id}/images</c>, but is otherwise the
    /// same as <see cref="IBrandService.UpdateImages(BrandUpdateImagesParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<BrandUpdateImagesResponse>> UpdateImages(
        BrandUpdateImagesParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateImages(BrandUpdateImagesParams, CancellationToken)"/>
    Task<HttpResponse<BrandUpdateImagesResponse>> UpdateImages(
        string id,
        BrandUpdateImagesParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
