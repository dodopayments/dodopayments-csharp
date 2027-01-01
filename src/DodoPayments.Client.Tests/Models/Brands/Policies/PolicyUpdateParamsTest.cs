using System;
using DodoPayments.Client.Models.Brands.Policies;

namespace DodoPayments.Client.Tests.Models.Brands.Policies;

public class PolicyUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new PolicyUpdateParams
        {
            ID = "brnd_8dFiAW42v28JzhlVSocjq",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        string expectedID = "brnd_8dFiAW42v28JzhlVSocjq";
        string expectedTermsOfService = "terms_of_service";
        string expectedPrivacyPolicy = "privacy_policy";
        string expectedRefundPolicy = "refund_policy";

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedTermsOfService, parameters.TermsOfService);
        Assert.Equal(expectedPrivacyPolicy, parameters.PrivacyPolicy);
        Assert.Equal(expectedRefundPolicy, parameters.RefundPolicy);
    }

    [Fact]
    public void OptionalNullableParamsUnsetAreNotSet_Works()
    {
        var parameters = new PolicyUpdateParams
        {
            ID = "brnd_8dFiAW42v28JzhlVSocjq",
            TermsOfService = "terms_of_service",
        };

        Assert.Null(parameters.PrivacyPolicy);
        Assert.False(parameters.RawBodyData.ContainsKey("privacy_policy"));
        Assert.Null(parameters.RefundPolicy);
        Assert.False(parameters.RawBodyData.ContainsKey("refund_policy"));
    }

    [Fact]
    public void OptionalNullableParamsSetToNullAreSetToNull_Works()
    {
        var parameters = new PolicyUpdateParams
        {
            ID = "brnd_8dFiAW42v28JzhlVSocjq",
            TermsOfService = "terms_of_service",

            PrivacyPolicy = null,
            RefundPolicy = null,
        };

        Assert.Null(parameters.PrivacyPolicy);
        Assert.True(parameters.RawBodyData.ContainsKey("privacy_policy"));
        Assert.Null(parameters.RefundPolicy);
        Assert.True(parameters.RawBodyData.ContainsKey("refund_policy"));
    }

    [Fact]
    public void Url_Works()
    {
        PolicyUpdateParams parameters = new()
        {
            ID = "brnd_8dFiAW42v28JzhlVSocjq",
            TermsOfService = "terms_of_service",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/brands/brnd_8dFiAW42v28JzhlVSocjq/policies"),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        PolicyUpdateParams parameters = new()
        {
            ID = "../a b?c",
            TermsOfService = "terms_of_service",
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri("https://live.dodopayments.com/brands/..%2Fa%20b%3Fc/policies"),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new PolicyUpdateParams
        {
            ID = "brnd_8dFiAW42v28JzhlVSocjq",
            TermsOfService = "terms_of_service",
            PrivacyPolicy = "privacy_policy",
            RefundPolicy = "refund_policy",
        };

        PolicyUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
