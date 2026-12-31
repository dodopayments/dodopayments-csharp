using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.UpsellFunnels;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IUpsellFunnelService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IUpsellFunnelServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUpsellFunnelService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Adds a funnel with the status `draft` and an empty draft.
    /// </summary>
    Task<UpsellFunnel> Create(
        UpsellFunnelCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gives one funnel with its live version and its draft.
    /// </summary>
    Task<UpsellFunnel> Retrieve(
        UpsellFunnelRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UpsellFunnelRetrieveParams, CancellationToken)"/>
    Task<UpsellFunnel> Retrieve(
        string id,
        UpsellFunnelRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Changes the name of the funnel. The versions do not change.
    /// </summary>
    Task<UpsellFunnel> Update(
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(UpsellFunnelUpdateParams, CancellationToken)"/>
    Task<UpsellFunnel> Update(
        string id,
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Lists the funnels of the business, the newest first.
    /// </summary>
    Task<UpsellFunnelListPage> List(
        UpsellFunnelListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Archives the funnel. A live funnel stops its offers. The funnel keeps its offers
    /// for a restore.
    /// </summary>
    Task<UpsellFunnel> Archive(
        UpsellFunnelArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(UpsellFunnelArchiveParams, CancellationToken)"/>
    Task<UpsellFunnel> Archive(
        string id,
        UpsellFunnelArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Makes the draft the live version of the funnel.
    /// </summary>
    Task<UpsellFunnel> Publish(
        UpsellFunnelPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(UpsellFunnelPublishParams, CancellationToken)"/>
    Task<UpsellFunnel> Publish(
        string id,
        UpsellFunnelPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Puts an archived funnel back to `draft`.
    /// </summary>
    Task<UpsellFunnel> Restore(
        UpsellFunnelRestoreParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Restore(UpsellFunnelRestoreParams, CancellationToken)"/>
    Task<UpsellFunnel> Restore(
        string id,
        UpsellFunnelRestoreParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gives the products and the collections that live funnels hold, and the products
    /// that can be an upgrade of `upgrade_from`. A publish can still refuse a product.
    /// </summary>
    Task<UpsellProductOptions> RetrieveProductOptions(
        UpsellFunnelRetrieveProductOptionsParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gives the result of each offer of one version, and the paths of the customers.
    /// The counts can be some minutes late.
    /// </summary>
    Task<UpsellReport> RetrieveReport(
        UpsellFunnelRetrieveReportParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveReport(UpsellFunnelRetrieveReportParams, CancellationToken)"/>
    Task<UpsellReport> RetrieveReport(
        string id,
        UpsellFunnelRetrieveReportParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Stops the offers of a live funnel. The funnel goes back to `draft` and keeps its
    /// offers.
    /// </summary>
    Task<UpsellFunnel> Unpublish(
        UpsellFunnelUnpublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unpublish(UpsellFunnelUnpublishParams, CancellationToken)"/>
    Task<UpsellFunnel> Unpublish(
        string id,
        UpsellFunnelUnpublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Replaces the draft of the funnel. The live version does not change until the
    /// next publish. The response has new offer IDs, which the next request can use as
    /// offer keys.
    /// </summary>
    Task<UpsellFunnel> UpdateDraft(
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateDraft(UpsellFunnelUpdateDraftParams, CancellationToken)"/>
    Task<UpsellFunnel> UpdateDraft(
        string id,
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IUpsellFunnelService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IUpsellFunnelServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IUpsellFunnelServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>post /upsell-funnels</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Create(UpsellFunnelCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Create(
        UpsellFunnelCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /upsell-funnels/{id}</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Retrieve(UpsellFunnelRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Retrieve(
        UpsellFunnelRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(UpsellFunnelRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Retrieve(
        string id,
        UpsellFunnelRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /upsell-funnels/{id}</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Update(UpsellFunnelUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Update(
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(UpsellFunnelUpdateParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Update(
        string id,
        UpsellFunnelUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /upsell-funnels</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.List(UpsellFunnelListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnelListPage>> List(
        UpsellFunnelListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /upsell-funnels/{id}/archive</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Archive(UpsellFunnelArchiveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Archive(
        UpsellFunnelArchiveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Archive(UpsellFunnelArchiveParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Archive(
        string id,
        UpsellFunnelArchiveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /upsell-funnels/{id}/publish</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Publish(UpsellFunnelPublishParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Publish(
        UpsellFunnelPublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Publish(UpsellFunnelPublishParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Publish(
        string id,
        UpsellFunnelPublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /upsell-funnels/{id}/restore</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Restore(UpsellFunnelRestoreParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Restore(
        UpsellFunnelRestoreParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Restore(UpsellFunnelRestoreParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Restore(
        string id,
        UpsellFunnelRestoreParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /upsell-funnels/product-options</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.RetrieveProductOptions(UpsellFunnelRetrieveProductOptionsParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellProductOptions>> RetrieveProductOptions(
        UpsellFunnelRetrieveProductOptionsParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /upsell-funnels/{id}/report</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.RetrieveReport(UpsellFunnelRetrieveReportParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellReport>> RetrieveReport(
        UpsellFunnelRetrieveReportParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveReport(UpsellFunnelRetrieveReportParams, CancellationToken)"/>
    Task<HttpResponse<UpsellReport>> RetrieveReport(
        string id,
        UpsellFunnelRetrieveReportParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>post /upsell-funnels/{id}/unpublish</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.Unpublish(UpsellFunnelUnpublishParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> Unpublish(
        UpsellFunnelUnpublishParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Unpublish(UpsellFunnelUnpublishParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> Unpublish(
        string id,
        UpsellFunnelUnpublishParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>put /upsell-funnels/{id}/draft</c>, but is otherwise the
    /// same as <see cref="IUpsellFunnelService.UpdateDraft(UpsellFunnelUpdateDraftParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<UpsellFunnel>> UpdateDraft(
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="UpdateDraft(UpsellFunnelUpdateDraftParams, CancellationToken)"/>
    Task<HttpResponse<UpsellFunnel>> UpdateDraft(
        string id,
        UpsellFunnelUpdateDraftParams parameters,
        CancellationToken cancellationToken = default
    );
}
