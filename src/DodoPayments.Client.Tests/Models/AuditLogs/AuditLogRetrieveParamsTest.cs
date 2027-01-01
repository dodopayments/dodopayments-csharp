using System;
using DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Tests.Models.AuditLogs;

public class AuditLogRetrieveParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new AuditLogRetrieveParams { ID = "id" };

        string expectedID = "id";

        Assert.Equal(expectedID, parameters.ID);
    }

    [Fact]
    public void Url_Works()
    {
        AuditLogRetrieveParams parameters = new() { ID = "id" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(new Uri("https://live.dodopayments.com/audit-logs/id"), url)
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        AuditLogRetrieveParams parameters = new() { ID = "../a b?c" };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/audit-logs/..%2Fa%20b%3Fc"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new AuditLogRetrieveParams { ID = "id" };

        AuditLogRetrieveParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
