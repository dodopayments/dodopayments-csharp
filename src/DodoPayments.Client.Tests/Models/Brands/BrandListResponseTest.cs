using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Exceptions;
using DodoPayments.Client.Models.Brands;

namespace DodoPayments.Client.Tests.Models.Brands;

public class BrandListResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
            WebsiteDomains =
            [
                new()
                {
                    AppealAllowed = true,
                    BrandID = "brand_id",
                    CanAppeal = true,
                    CanResubmit = true,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DomainName = "domain_name",
                    SharedHost = true,
                    Status = Status.Draft,
                    SubmittedUrls = ["string"],
                    WebsiteDomainID = "website_domain_id",
                    Appeal = new()
                    {
                        Note = "note",
                        SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = AppealStatus.Pending,
                        DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Url = "url",
                    },
                    FailureReason = "failure_reason",
                    HoldReason = "hold_reason",
                },
            ],
        };

        List<Brand> expectedItems =
        [
            new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                Enabled = true,
                StatementDescriptor = "statement_descriptor",
                VerificationEnabled = true,
                VerificationStatus = VerificationStatus.Success,
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Description = "description",
                Image = "image",
                Name = "name",
                ReasonForHold = "reason_for_hold",
                SupportEmail = "support_email",
                Url = "url",
            },
        ];
        List<WebsiteDomain> expectedWebsiteDomains =
        [
            new()
            {
                AppealAllowed = true,
                BrandID = "brand_id",
                CanAppeal = true,
                CanResubmit = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DomainName = "domain_name",
                SharedHost = true,
                Status = Status.Draft,
                SubmittedUrls = ["string"],
                WebsiteDomainID = "website_domain_id",
                Appeal = new()
                {
                    Note = "note",
                    SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = AppealStatus.Pending,
                    DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Url = "url",
                },
                FailureReason = "failure_reason",
                HoldReason = "hold_reason",
            },
        ];

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
        Assert.NotNull(model.WebsiteDomains);
        Assert.Equal(expectedWebsiteDomains.Count, model.WebsiteDomains.Count);
        for (int i = 0; i < expectedWebsiteDomains.Count; i++)
        {
            Assert.Equal(expectedWebsiteDomains[i], model.WebsiteDomains[i]);
        }
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
            WebsiteDomains =
            [
                new()
                {
                    AppealAllowed = true,
                    BrandID = "brand_id",
                    CanAppeal = true,
                    CanResubmit = true,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DomainName = "domain_name",
                    SharedHost = true,
                    Status = Status.Draft,
                    SubmittedUrls = ["string"],
                    WebsiteDomainID = "website_domain_id",
                    Appeal = new()
                    {
                        Note = "note",
                        SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = AppealStatus.Pending,
                        DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Url = "url",
                    },
                    FailureReason = "failure_reason",
                    HoldReason = "hold_reason",
                },
            ],
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandListResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
            WebsiteDomains =
            [
                new()
                {
                    AppealAllowed = true,
                    BrandID = "brand_id",
                    CanAppeal = true,
                    CanResubmit = true,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DomainName = "domain_name",
                    SharedHost = true,
                    Status = Status.Draft,
                    SubmittedUrls = ["string"],
                    WebsiteDomainID = "website_domain_id",
                    Appeal = new()
                    {
                        Note = "note",
                        SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = AppealStatus.Pending,
                        DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Url = "url",
                    },
                    FailureReason = "failure_reason",
                    HoldReason = "hold_reason",
                },
            ],
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<BrandListResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<Brand> expectedItems =
        [
            new()
            {
                BrandID = "brand_id",
                BusinessID = "business_id",
                Enabled = true,
                StatementDescriptor = "statement_descriptor",
                VerificationEnabled = true,
                VerificationStatus = VerificationStatus.Success,
                ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Description = "description",
                Image = "image",
                Name = "name",
                ReasonForHold = "reason_for_hold",
                SupportEmail = "support_email",
                Url = "url",
            },
        ];
        List<WebsiteDomain> expectedWebsiteDomains =
        [
            new()
            {
                AppealAllowed = true,
                BrandID = "brand_id",
                CanAppeal = true,
                CanResubmit = true,
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                DomainName = "domain_name",
                SharedHost = true,
                Status = Status.Draft,
                SubmittedUrls = ["string"],
                WebsiteDomainID = "website_domain_id",
                Appeal = new()
                {
                    Note = "note",
                    SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Status = AppealStatus.Pending,
                    DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Url = "url",
                },
                FailureReason = "failure_reason",
                HoldReason = "hold_reason",
            },
        ];

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
        Assert.NotNull(deserialized.WebsiteDomains);
        Assert.Equal(expectedWebsiteDomains.Count, deserialized.WebsiteDomains.Count);
        for (int i = 0; i < expectedWebsiteDomains.Count; i++)
        {
            Assert.Equal(expectedWebsiteDomains[i], deserialized.WebsiteDomains[i]);
        }
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
            WebsiteDomains =
            [
                new()
                {
                    AppealAllowed = true,
                    BrandID = "brand_id",
                    CanAppeal = true,
                    CanResubmit = true,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DomainName = "domain_name",
                    SharedHost = true,
                    Status = Status.Draft,
                    SubmittedUrls = ["string"],
                    WebsiteDomainID = "website_domain_id",
                    Appeal = new()
                    {
                        Note = "note",
                        SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = AppealStatus.Pending,
                        DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Url = "url",
                    },
                    FailureReason = "failure_reason",
                    HoldReason = "hold_reason",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
        };

        Assert.Null(model.WebsiteDomains);
        Assert.False(model.RawData.ContainsKey("website_domains"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesUnsetValidation_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullAreNotSet_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],

            // Null should be interpreted as omitted for these properties
            WebsiteDomains = null,
        };

        Assert.Null(model.WebsiteDomains);
        Assert.False(model.RawData.ContainsKey("website_domains"));
    }

    [Fact]
    public void OptionalNonNullablePropertiesSetToNullValidation_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],

            // Null should be interpreted as omitted for these properties
            WebsiteDomains = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new BrandListResponse
        {
            Items =
            [
                new()
                {
                    BrandID = "brand_id",
                    BusinessID = "business_id",
                    Enabled = true,
                    StatementDescriptor = "statement_descriptor",
                    VerificationEnabled = true,
                    VerificationStatus = VerificationStatus.Success,
                    ArchivedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Description = "description",
                    Image = "image",
                    Name = "name",
                    ReasonForHold = "reason_for_hold",
                    SupportEmail = "support_email",
                    Url = "url",
                },
            ],
            WebsiteDomains =
            [
                new()
                {
                    AppealAllowed = true,
                    BrandID = "brand_id",
                    CanAppeal = true,
                    CanResubmit = true,
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    DomainName = "domain_name",
                    SharedHost = true,
                    Status = Status.Draft,
                    SubmittedUrls = ["string"],
                    WebsiteDomainID = "website_domain_id",
                    Appeal = new()
                    {
                        Note = "note",
                        SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Status = AppealStatus.Pending,
                        DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                        Url = "url",
                    },
                    FailureReason = "failure_reason",
                    HoldReason = "hold_reason",
                },
            ],
        };

        BrandListResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class WebsiteDomainTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
            Appeal = new()
            {
                Note = "note",
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = AppealStatus.Pending,
                DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Url = "url",
            },
            FailureReason = "failure_reason",
            HoldReason = "hold_reason",
        };

        bool expectedAppealAllowed = true;
        string expectedBrandID = "brand_id";
        bool expectedCanAppeal = true;
        bool expectedCanResubmit = true;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDomainName = "domain_name";
        bool expectedSharedHost = true;
        ApiEnum<string, Status> expectedStatus = Status.Draft;
        List<string> expectedSubmittedUrls = ["string"];
        string expectedWebsiteDomainID = "website_domain_id";
        Appeal expectedAppeal = new()
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };
        string expectedFailureReason = "failure_reason";
        string expectedHoldReason = "hold_reason";

        Assert.Equal(expectedAppealAllowed, model.AppealAllowed);
        Assert.Equal(expectedBrandID, model.BrandID);
        Assert.Equal(expectedCanAppeal, model.CanAppeal);
        Assert.Equal(expectedCanResubmit, model.CanResubmit);
        Assert.Equal(expectedCreatedAt, model.CreatedAt);
        Assert.Equal(expectedDomainName, model.DomainName);
        Assert.Equal(expectedSharedHost, model.SharedHost);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedSubmittedUrls.Count, model.SubmittedUrls.Count);
        for (int i = 0; i < expectedSubmittedUrls.Count; i++)
        {
            Assert.Equal(expectedSubmittedUrls[i], model.SubmittedUrls[i]);
        }
        Assert.Equal(expectedWebsiteDomainID, model.WebsiteDomainID);
        Assert.Equal(expectedAppeal, model.Appeal);
        Assert.Equal(expectedFailureReason, model.FailureReason);
        Assert.Equal(expectedHoldReason, model.HoldReason);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
            Appeal = new()
            {
                Note = "note",
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = AppealStatus.Pending,
                DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Url = "url",
            },
            FailureReason = "failure_reason",
            HoldReason = "hold_reason",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebsiteDomain>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
            Appeal = new()
            {
                Note = "note",
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = AppealStatus.Pending,
                DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Url = "url",
            },
            FailureReason = "failure_reason",
            HoldReason = "hold_reason",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<WebsiteDomain>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        bool expectedAppealAllowed = true;
        string expectedBrandID = "brand_id";
        bool expectedCanAppeal = true;
        bool expectedCanResubmit = true;
        DateTimeOffset expectedCreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedDomainName = "domain_name";
        bool expectedSharedHost = true;
        ApiEnum<string, Status> expectedStatus = Status.Draft;
        List<string> expectedSubmittedUrls = ["string"];
        string expectedWebsiteDomainID = "website_domain_id";
        Appeal expectedAppeal = new()
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };
        string expectedFailureReason = "failure_reason";
        string expectedHoldReason = "hold_reason";

        Assert.Equal(expectedAppealAllowed, deserialized.AppealAllowed);
        Assert.Equal(expectedBrandID, deserialized.BrandID);
        Assert.Equal(expectedCanAppeal, deserialized.CanAppeal);
        Assert.Equal(expectedCanResubmit, deserialized.CanResubmit);
        Assert.Equal(expectedCreatedAt, deserialized.CreatedAt);
        Assert.Equal(expectedDomainName, deserialized.DomainName);
        Assert.Equal(expectedSharedHost, deserialized.SharedHost);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedSubmittedUrls.Count, deserialized.SubmittedUrls.Count);
        for (int i = 0; i < expectedSubmittedUrls.Count; i++)
        {
            Assert.Equal(expectedSubmittedUrls[i], deserialized.SubmittedUrls[i]);
        }
        Assert.Equal(expectedWebsiteDomainID, deserialized.WebsiteDomainID);
        Assert.Equal(expectedAppeal, deserialized.Appeal);
        Assert.Equal(expectedFailureReason, deserialized.FailureReason);
        Assert.Equal(expectedHoldReason, deserialized.HoldReason);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
            Appeal = new()
            {
                Note = "note",
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = AppealStatus.Pending,
                DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Url = "url",
            },
            FailureReason = "failure_reason",
            HoldReason = "hold_reason",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
        };

        Assert.Null(model.Appeal);
        Assert.False(model.RawData.ContainsKey("appeal"));
        Assert.Null(model.FailureReason);
        Assert.False(model.RawData.ContainsKey("failure_reason"));
        Assert.Null(model.HoldReason);
        Assert.False(model.RawData.ContainsKey("hold_reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",

            Appeal = null,
            FailureReason = null,
            HoldReason = null,
        };

        Assert.Null(model.Appeal);
        Assert.True(model.RawData.ContainsKey("appeal"));
        Assert.Null(model.FailureReason);
        Assert.True(model.RawData.ContainsKey("failure_reason"));
        Assert.Null(model.HoldReason);
        Assert.True(model.RawData.ContainsKey("hold_reason"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",

            Appeal = null,
            FailureReason = null,
            HoldReason = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new WebsiteDomain
        {
            AppealAllowed = true,
            BrandID = "brand_id",
            CanAppeal = true,
            CanResubmit = true,
            CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            DomainName = "domain_name",
            SharedHost = true,
            Status = Status.Draft,
            SubmittedUrls = ["string"],
            WebsiteDomainID = "website_domain_id",
            Appeal = new()
            {
                Note = "note",
                SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Status = AppealStatus.Pending,
                DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Url = "url",
            },
            FailureReason = "failure_reason",
            HoldReason = "hold_reason",
        };

        WebsiteDomain copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class StatusTest : TestBase
{
    [Theory]
    [InlineData(Status.Draft)]
    [InlineData(Status.UnderReview)]
    [InlineData(Status.OnHold)]
    [InlineData(Status.Approved)]
    [InlineData(Status.Failed)]
    public void Validation_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(Status.Draft)]
    [InlineData(Status.UnderReview)]
    [InlineData(Status.OnHold)]
    [InlineData(Status.Approved)]
    [InlineData(Status.Failed)]
    public void SerializationRoundtrip_Works(Status rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, Status> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, Status>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}

public class AppealTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };

        string expectedNote = "note";
        DateTimeOffset expectedSentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, AppealStatus> expectedStatus = AppealStatus.Pending;
        DateTimeOffset expectedDecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedUrl = "url";

        Assert.Equal(expectedNote, model.Note);
        Assert.Equal(expectedSentAt, model.SentAt);
        Assert.Equal(expectedStatus, model.Status);
        Assert.Equal(expectedDecidedAt, model.DecidedAt);
        Assert.Equal(expectedUrl, model.Url);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Appeal>(json, ModelBase.SerializerOptions);

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<Appeal>(element, ModelBase.SerializerOptions);
        Assert.NotNull(deserialized);

        string expectedNote = "note";
        DateTimeOffset expectedSentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        ApiEnum<string, AppealStatus> expectedStatus = AppealStatus.Pending;
        DateTimeOffset expectedDecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z");
        string expectedUrl = "url";

        Assert.Equal(expectedNote, deserialized.Note);
        Assert.Equal(expectedSentAt, deserialized.SentAt);
        Assert.Equal(expectedStatus, deserialized.Status);
        Assert.Equal(expectedDecidedAt, deserialized.DecidedAt);
        Assert.Equal(expectedUrl, deserialized.Url);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
        };

        Assert.Null(model.DecidedAt);
        Assert.False(model.RawData.ContainsKey("decided_at"));
        Assert.Null(model.Url);
        Assert.False(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,

            DecidedAt = null,
            Url = null,
        };

        Assert.Null(model.DecidedAt);
        Assert.True(model.RawData.ContainsKey("decided_at"));
        Assert.Null(model.Url);
        Assert.True(model.RawData.ContainsKey("url"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,

            DecidedAt = null,
            Url = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new Appeal
        {
            Note = "note",
            SentAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Status = AppealStatus.Pending,
            DecidedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
            Url = "url",
        };

        Appeal copied = new(model);

        Assert.Equal(model, copied);
    }
}

public class AppealStatusTest : TestBase
{
    [Theory]
    [InlineData(AppealStatus.Pending)]
    [InlineData(AppealStatus.Approved)]
    [InlineData(AppealStatus.Rejected)]
    public void Validation_Works(AppealStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AppealStatus> value = rawValue;
        value.Validate();
    }

    [Fact]
    public void InvalidEnumValidationThrows_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AppealStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );

        Assert.NotNull(value);
        Assert.Throws<DodoPaymentsInvalidDataException>(() => value.Validate());
    }

    [Theory]
    [InlineData(AppealStatus.Pending)]
    [InlineData(AppealStatus.Approved)]
    [InlineData(AppealStatus.Rejected)]
    public void SerializationRoundtrip_Works(AppealStatus rawValue)
    {
        // force implicit conversion because Theory can't do that for us
        ApiEnum<string, AppealStatus> value = rawValue;

        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AppealStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }

    [Fact]
    public void InvalidEnumSerializationRoundtrip_Works()
    {
        var value = JsonSerializer.Deserialize<ApiEnum<string, AppealStatus>>(
            JsonSerializer.SerializeToElement("invalid value"),
            ModelBase.SerializerOptions
        );
        string json = JsonSerializer.Serialize(value, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<ApiEnum<string, AppealStatus>>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(value, deserialized);
    }
}
