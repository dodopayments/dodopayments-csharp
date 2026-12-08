using System;
using System.Threading;
using System.Threading.Tasks;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Services;

/// <summary>
/// NOTE: Do not inherit from this type outside the SDK unless you're okay with breaking
/// changes in non-major versions. We may add new methods in the future that cause
/// existing derived classes to break.
/// </summary>
public interface IAuditLogService
{
    /// <summary>
    /// Returns a view of this service that provides access to raw HTTP responses
    /// for each method.
    /// </summary>
    IAuditLogServiceWithRawResponse WithRawResponse { get; }

    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAuditLogService WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Gives one entry of the Audit Log, with its bodies and its headers.
    /// </summary>
    Task<AuditEntry> Retrieve(
        AuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(AuditLogRetrieveParams, CancellationToken)"/>
    Task<AuditEntry> Retrieve(
        string id,
        AuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Gives one page of the Audit Log of the business in the mode of the API key,
    /// newest first.
    /// </summary>
    Task<AuditLogListPage> List(
        AuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}

/// <summary>
/// A view of <see cref="IAuditLogService"/> that provides access to raw
/// HTTP responses for each method.
/// </summary>
public interface IAuditLogServiceWithRawResponse
{
    /// <summary>
    /// Returns a view of this service with the given option modifications applied.
    ///
    /// <para>The original service is not modified.</para>
    /// </summary>
    IAuditLogServiceWithRawResponse WithOptions(Func<ClientOptions, ClientOptions> modifier);

    /// <summary>
    /// Returns a raw HTTP response for <c>get /audit-logs/{id}</c>, but is otherwise the
    /// same as <see cref="IAuditLogService.Retrieve(AuditLogRetrieveParams, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<AuditEntry>> Retrieve(
        AuditLogRetrieveParams parameters,
        CancellationToken cancellationToken = default
    );

    /// <inheritdoc cref="Retrieve(AuditLogRetrieveParams, CancellationToken)"/>
    Task<HttpResponse<AuditEntry>> Retrieve(
        string id,
        AuditLogRetrieveParams? parameters = null,
        CancellationToken cancellationToken = default
    );

    /// <summary>
    /// Returns a raw HTTP response for <c>get /audit-logs</c>, but is otherwise the
    /// same as <see cref="IAuditLogService.List(AuditLogListParams?, CancellationToken)"/>.
    /// </summary>
    Task<HttpResponse<AuditLogListPage>> List(
        AuditLogListParams? parameters = null,
        CancellationToken cancellationToken = default
    );
}
