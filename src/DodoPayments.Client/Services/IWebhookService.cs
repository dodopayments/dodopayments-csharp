using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Webhooks;
using DodoPayments.Client.Services.Webhooks;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IWebhookService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IWebhookServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IHeaderService Headers { get; }

    /// <summary>
    /// Create a new webhook
    /// </summary>
    Task<WebhookDetails> Create(
        WebhookCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get a webhook by id
    /// </summary>
    Task<WebhookDetails> Retrieve(
        WebhookRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(WebhookRetrieveParams, CancellationToken)"/>
    Task<WebhookDetails> Retrieve(
        string webhookID,
        WebhookRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Patch a webhook by id
    /// </summary>
    Task<WebhookDetails> Update(
        WebhookUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookUpdateParams, CancellationToken)"/>
    Task<WebhookDetails> Update(
        string webhookID,
        WebhookUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// List all webhooks
    /// </summary>
    Task<WebhookListPage> List(
        WebhookListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Delete a webhook by id
    /// </summary>
    Task Delete(WebhookDeleteParams parameters, CancellationToken cancellationToken = default);

    /// <inheritdoc cref="Delete(WebhookDeleteParams, CancellationToken)"/>
    Task Delete(
        string webhookID,
        WebhookDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Get webhook secret by id
    /// </summary>
    Task<WebhookRetrieveSecretResponse> RetrieveSecret(
        WebhookRetrieveSecretParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveSecret(WebhookRetrieveSecretParams, CancellationToken)"/>
    Task<WebhookRetrieveSecretResponse> RetrieveSecret(
        string webhookID,
        WebhookRetrieveSecretParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Reads the event of a webhook. This method does not verify the signature.
    ///
    /// <para>The event has no <c>Value</c> when this version does not know its type. <c>Json</c> has the JSON.</para>
    /// </summary>
    /// <param name="body">The body of the request, as it was received.</param>
    /// <exception cref="DodoPaymentsInvalidDataException">The body is not valid JSON.</exception>
    UnsafeUnwrapWebhookEvent UnsafeUnwrap(string body);

    /// <summary>
    /// Verifies the signature of a webhook and reads its event.
    ///
    /// <para>The event has no <c>Value</c> when this version does not know its type. <c>Json</c> has the JSON.</para>
    /// </summary>
    /// <param name="body">The body of the request, as it was received.</param>
    /// <param name="headers">The headers of the request. Their names can have any casing.</param>
    /// <param name="key">The webhook key. The key of the client is used when this is null.</param>
    /// <exception cref="DodoPaymentsWebhookException">
    /// The signature is not valid, its time is more than 5 minutes from now, or a header or the key is missing.
    /// </exception>
    /// <exception cref="DodoPaymentsInvalidDataException">The body is not valid JSON.</exception>
    UnwrapWebhookEvent Unwrap<TValue>(
        string body,
        IEnumerable<KeyValuePair<string, TValue>> headers,
        string? key = null
    );

    /// <summary>
    /// Verifies the signature of a webhook and reads its event.
    ///
    /// <para>The event has no <c>Value</c> when this version does not know its type. <c>Json</c> has the JSON.</para>
    /// </summary>
    /// <param name="body">The body of the request, as it was received.</param>
    /// <param name="headers">The headers of the request. Their names can have any casing.</param>
    /// <param name="key">The webhook key. The key of the client is used when this is null.</param>
    /// <exception cref="DodoPaymentsWebhookException">
    /// The signature is not valid, its time is more than 5 minutes from now, or a header or the key is missing.
    /// </exception>
    /// <exception cref="DodoPaymentsInvalidDataException">The body is not valid JSON.</exception>
    UnwrapWebhookEvent Unwrap(string body, NameValueCollection headers, string? key = null);
}

/// <summary>
/// A view of <see cref="IWebhookService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IWebhookServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IWebhookServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    IHeaderServiceWithRawResponse Headers { get; }

    /// <summary>
    /// Returns a raw HTTP response for <c>post /webhooks</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Create(WebhookCreateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookDetails>> Create(
        WebhookCreateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhooks/{webhook_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Retrieve(WebhookRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookDetails>> Retrieve(
        WebhookRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(WebhookRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<WebhookDetails>> Retrieve(
        string webhookID,
        WebhookRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>patch /webhooks/{webhook_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Update(WebhookUpdateParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookDetails>> Update(
        WebhookUpdateParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Update(WebhookUpdateParams, CancellationToken)"/>
    Task<HttpResponse<WebhookDetails>> Update(
        string webhookID,
        WebhookUpdateParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhooks</c>, but is otherwise the
    /// same as <see cref="IWebhookService.List(WebhookListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookListPage>> List(
        WebhookListParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>delete /webhooks/{webhook_id}</c>, but is otherwise the
    /// same as <see cref="IWebhookService.Delete(WebhookDeleteParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse> Delete(
        WebhookDeleteParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Delete(WebhookDeleteParams, CancellationToken)"/>
    Task<HttpResponse> Delete(
        string webhookID,
        WebhookDeleteParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /webhooks/{webhook_id}/secret</c>, but is otherwise the
    /// same as <see cref="IWebhookService.RetrieveSecret(WebhookRetrieveSecretParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<WebhookRetrieveSecretResponse>> RetrieveSecret(
        WebhookRetrieveSecretParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="RetrieveSecret(WebhookRetrieveSecretParams, CancellationToken)"/>
    Task<HttpResponse<WebhookRetrieveSecretResponse>> RetrieveSecret(
        string webhookID,
        WebhookRetrieveSecretParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
