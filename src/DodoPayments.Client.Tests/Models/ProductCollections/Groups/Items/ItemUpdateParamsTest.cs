using System;
using DodoPayments.Client.Models.ProductCollections.Groups.Items;

namespace DodoPayments.Client.Tests.Models.ProductCollections.Groups.Items;

public class ItemUpdateParamsTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var parameters = new ItemUpdateParams
        {
            ID = "pdc_8BWv0hojwUH7iCDabr0NI",
            GroupID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ItemID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Status = true,
        };

        string expectedID = "pdc_8BWv0hojwUH7iCDabr0NI";
        string expectedGroupID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        string expectedItemID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e";
        bool expectedStatus = true;

        Assert.Equal(expectedID, parameters.ID);
        Assert.Equal(expectedGroupID, parameters.GroupID);
        Assert.Equal(expectedItemID, parameters.ItemID);
        Assert.Equal(expectedStatus, parameters.Status);
    }

    [Fact]
    public void Url_Works()
    {
        ItemUpdateParams parameters = new()
        {
            ID = "pdc_8BWv0hojwUH7iCDabr0NI",
            GroupID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ItemID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Status = true,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/product-collections/pdc_8BWv0hojwUH7iCDabr0NI/groups/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e/items/182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e"
                ),
                url
            )
        );
    }

    [Fact]
    public void Url_EscapesPathParams()
    {
        ItemUpdateParams parameters = new()
        {
            ID = "../a b?c",
            GroupID = "../a b?c",
            ItemID = "../a b?c",
            Status = true,
        };

        var url = parameters.Url(new() { BearerToken = "My Bearer Token" });

        Assert.True(
            TestBase.UrisEqual(
                new Uri(
                    "https://live.dodopayments.com/product-collections/..%2Fa%20b%3Fc/groups/..%2Fa%20b%3Fc/items/..%2Fa%20b%3Fc"
                ),
                url
            )
        );
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var parameters = new ItemUpdateParams
        {
            ID = "pdc_8BWv0hojwUH7iCDabr0NI",
            GroupID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            ItemID = "182bd5e5-6e1a-4fe4-a799-aa6d9a6ab26e",
            Status = true,
        };

        ItemUpdateParams copied = new(parameters);

        Assert.Equal(parameters, copied);
    }
}
