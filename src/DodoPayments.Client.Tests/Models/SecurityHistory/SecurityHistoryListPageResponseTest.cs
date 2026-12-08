using System;
using System.Collections.Generic;
using System.Text.Json;
using DodoPayments.Client.Core;
using DodoPayments.Client.Models.SecurityHistory;
using AuditLogs = DodoPayments.Client.Models.AuditLogs;

namespace DodoPayments.Client.Tests.Models.SecurityHistory;

public class SecurityHistoryListPageResponseTest : TestBase
{
    [Fact]
    public void FieldRoundtrip_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
            NextCursor = "next_cursor",
        };

        List<AuditLogs::AuditEntry> expectedItems =
        [
            new()
            {
                ID = "id",
                Action = "action",
                Actor = new()
                {
                    Type = AuditLogs::Type.MerchantUser,
                    CredentialID = "credential_id",
                    CredentialName = "credential_name",
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Role = "role",
                },
                Category = "category",
                Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                Context = new()
                {
                    BusinessID = "business_id",
                    BrandID = "brand_id",
                    LiveMode = true,
                },
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Device = new() { ID = "id", UserAgent = "user_agent" },
                IP = new()
                {
                    Address = "address",
                    City = "city",
                    Country = "country",
                    Latitude = 0,
                    Longitude = 0,
                },
                Log = AuditLogs::Log.Security,
                ObjectIds = ["string"],
                Request = new()
                {
                    BodyBytes = 0,
                    ID = "id",
                    Body = "body",
                    Endpoint = "endpoint",
                    Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Method = "method",
                },
                Status = AuditLogs::AuditEntryStatus.Pending,
                Summary = "summary",
                Surface = AuditLogs::AuditEntrySurface.Dashboard,
                Error = new() { Code = "code", Message = "message" },
                Response = new()
                {
                    BodyBytes = 0,
                    HttpStatus = 0,
                    Body = "body",
                    Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            },
        ];
        string expectedNextCursor = "next_cursor";

        Assert.Equal(expectedItems.Count, model.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], model.Items[i]);
        }
        Assert.Equal(expectedNextCursor, model.NextCursor);
    }

    [Fact]
    public void SerializationRoundtrip_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
            NextCursor = "next_cursor",
        };

        string json = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityHistoryListPageResponse>(
            json,
            ModelBase.SerializerOptions
        );

        Assert.Equal(model, deserialized);
    }

    [Fact]
    public void FieldRoundtripThroughSerialization_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
            NextCursor = "next_cursor",
        };

        string element = JsonSerializer.Serialize(model, ModelBase.SerializerOptions);
        var deserialized = JsonSerializer.Deserialize<SecurityHistoryListPageResponse>(
            element,
            ModelBase.SerializerOptions
        );
        Assert.NotNull(deserialized);

        List<AuditLogs::AuditEntry> expectedItems =
        [
            new()
            {
                ID = "id",
                Action = "action",
                Actor = new()
                {
                    Type = AuditLogs::Type.MerchantUser,
                    CredentialID = "credential_id",
                    CredentialName = "credential_name",
                    CustomerID = "customer_id",
                    Email = "email",
                    Name = "name",
                    Role = "role",
                },
                Category = "category",
                Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                Context = new()
                {
                    BusinessID = "business_id",
                    BrandID = "brand_id",
                    LiveMode = true,
                },
                CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                Device = new() { ID = "id", UserAgent = "user_agent" },
                IP = new()
                {
                    Address = "address",
                    City = "city",
                    Country = "country",
                    Latitude = 0,
                    Longitude = 0,
                },
                Log = AuditLogs::Log.Security,
                ObjectIds = ["string"],
                Request = new()
                {
                    BodyBytes = 0,
                    ID = "id",
                    Body = "body",
                    Endpoint = "endpoint",
                    Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Method = "method",
                },
                Status = AuditLogs::AuditEntryStatus.Pending,
                Summary = "summary",
                Surface = AuditLogs::AuditEntrySurface.Dashboard,
                Error = new() { Code = "code", Message = "message" },
                Response = new()
                {
                    BodyBytes = 0,
                    HttpStatus = 0,
                    Body = "body",
                    Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                },
            },
        ];
        string expectedNextCursor = "next_cursor";

        Assert.Equal(expectedItems.Count, deserialized.Items.Count);
        for (int i = 0; i < expectedItems.Count; i++)
        {
            Assert.Equal(expectedItems[i], deserialized.Items[i]);
        }
        Assert.Equal(expectedNextCursor, deserialized.NextCursor);
    }

    [Fact]
    public void Validation_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
            NextCursor = "next_cursor",
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetAreNotSet_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
        };

        Assert.Null(model.NextCursor);
        Assert.False(model.RawData.ContainsKey("next_cursor"));
    }

    [Fact]
    public void OptionalNullablePropertiesUnsetValidation_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
        };

        model.Validate();
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullAreSetToNull_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],

            NextCursor = null,
        };

        Assert.Null(model.NextCursor);
        Assert.True(model.RawData.ContainsKey("next_cursor"));
    }

    [Fact]
    public void OptionalNullablePropertiesSetToNullValidation_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],

            NextCursor = null,
        };

        model.Validate();
    }

    [Fact]
    public void CopyConstructor_Works()
    {
        var model = new SecurityHistoryListPageResponse
        {
            Items =
            [
                new()
                {
                    ID = "id",
                    Action = "action",
                    Actor = new()
                    {
                        Type = AuditLogs::Type.MerchantUser,
                        CredentialID = "credential_id",
                        CredentialName = "credential_name",
                        CustomerID = "customer_id",
                        Email = "email",
                        Name = "name",
                        Role = "role",
                    },
                    Category = "category",
                    Changes = JsonSerializer.Deserialize<JsonElement>("{}"),
                    Context = new()
                    {
                        BusinessID = "business_id",
                        BrandID = "brand_id",
                        LiveMode = true,
                    },
                    CreatedAt = DateTimeOffset.Parse("2019-12-27T18:11:19.117Z"),
                    Device = new() { ID = "id", UserAgent = "user_agent" },
                    IP = new()
                    {
                        Address = "address",
                        City = "city",
                        Country = "country",
                        Latitude = 0,
                        Longitude = 0,
                    },
                    Log = AuditLogs::Log.Security,
                    ObjectIds = ["string"],
                    Request = new()
                    {
                        BodyBytes = 0,
                        ID = "id",
                        Body = "body",
                        Endpoint = "endpoint",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                        Method = "method",
                    },
                    Status = AuditLogs::AuditEntryStatus.Pending,
                    Summary = "summary",
                    Surface = AuditLogs::AuditEntrySurface.Dashboard,
                    Error = new() { Code = "code", Message = "message" },
                    Response = new()
                    {
                        BodyBytes = 0,
                        HttpStatus = 0,
                        Body = "body",
                        Headers = JsonSerializer.Deserialize<JsonElement>("{}"),
                    },
                },
            ],
            NextCursor = "next_cursor",
        };

        SecurityHistoryListPageResponse copied = new(model);

        Assert.Equal(model, copied);
    }
}
