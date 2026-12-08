using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.SecurityHistory;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface ISecurityHistoryService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    ISecurityHistoryServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISecurityHistoryService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Gives one page of the Security History of the business, newest first.
    /// </summary>
    Task<SecurityHistoryListPage> List(
        SecurityHistoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="ISecurityHistoryService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface ISecurityHistoryServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    ISecurityHistoryServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /security-history</c>, but is otherwise the
    /// same as <see cref="ISecurityHistoryService.List(SecurityHistoryListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<SecurityHistoryListPage>> List(
        SecurityHistoryListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
