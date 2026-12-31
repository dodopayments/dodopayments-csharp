using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using DodoPayments.Client.Core;

namespace DodoPayments.Client.Models.Moderation;

/// <summary>
/// Your moderation usage.
/// </summary>
[JsonConverter(
    typeof(JsonModelConverter<
        ModerationRetrieveUsageResponse,
        ModerationRetrieveUsageResponseFromRaw
    >)
)]
public sealed record class ModerationRetrieveUsageResponse : JsonModel
{
    /// <summary>
    /// Your billable screens per UTC day for the last 30 days, charged or not. A
    /// day with no screens is not in the list.
    /// </summary>
    public required IReadOnlyList<Daily> Daily
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<ImmutableArray<Daily>>("daily");
        }
        init
        {
            this._rawData.Set<ImmutableArray<Daily>>(
                "daily",
                ImmutableArray.ToImmutableArray(value)
            );
        }
    }

    /// <summary>
    /// Billable screens still needed to fill the next block of 1000. A full block
    /// is charged within one hour, so this value is 1000 when your unbilled screens
    /// fill whole blocks.
    /// </summary>
    public required long ScreensToNextBlock
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("screens_to_next_block");
        }
        init { this._rawData.Set("screens_to_next_block", value); }
    }

    /// <summary>
    /// Your real test-mode screens for this week. Null in live mode, and when test
    /// mode has no real screens at this time.
    /// </summary>
    public required TestScreens? TestScreens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNullableClass<TestScreens>("test_screens");
        }
        init { this._rawData.Set("test_screens", value); }
    }

    /// <summary>
    /// Billable screens that Dodo Payments has not charged for yet.
    /// </summary>
    public required long UnbilledScreens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("unbilled_screens");
        }
        init { this._rawData.Set("unbilled_screens", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        foreach (var item in this.Daily)
        {
            item.Validate();
        }
        _ = this.ScreensToNextBlock;
        this.TestScreens?.Validate();
        _ = this.UnbilledScreens;
    }

    public ModerationRetrieveUsageResponse() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public ModerationRetrieveUsageResponse(
        ModerationRetrieveUsageResponse moderationRetrieveUsageResponse
    )
        : base(moderationRetrieveUsageResponse) { }
#pragma warning restore CS8618

    public ModerationRetrieveUsageResponse(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    ModerationRetrieveUsageResponse(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="ModerationRetrieveUsageResponseFromRaw.FromRawUnchecked"/>
    public static ModerationRetrieveUsageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    )
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class ModerationRetrieveUsageResponseFromRaw : IFromRawJson<ModerationRetrieveUsageResponse>
{
    /// <inheritdoc/>
    public ModerationRetrieveUsageResponse FromRawUnchecked(
        IReadOnlyDictionary<string, JsonElement> rawData
    ) => ModerationRetrieveUsageResponse.FromRawUnchecked(rawData);
}

[JsonConverter(typeof(JsonModelConverter<Daily, DailyFromRaw>))]
public sealed record class Daily : JsonModel
{
    /// <summary>
    /// The UTC day.
    /// </summary>
    public required string Date
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullClass<string>("date");
        }
        init { this._rawData.Set("date", value); }
    }

    /// <summary>
    /// Billable screens on that day.
    /// </summary>
    public required long Screens
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<long>("screens");
        }
        init { this._rawData.Set("screens", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Date;
        _ = this.Screens;
    }

    public Daily() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public Daily(Daily daily)
        : base(daily) { }
#pragma warning restore CS8618

    public Daily(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    Daily(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="DailyFromRaw.FromRawUnchecked"/>
    public static Daily FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class DailyFromRaw : IFromRawJson<Daily>
{
    /// <inheritdoc/>
    public Daily FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        Daily.FromRawUnchecked(rawData);
}

/// <summary>
/// Your real test-mode screens for this week. Null in live mode, and when test mode
/// has no real screens at this time.
/// </summary>
[JsonConverter(typeof(JsonModelConverter<TestScreens, TestScreensFromRaw>))]
public sealed record class TestScreens : JsonModel
{
    /// <summary>
    /// The real test-mode screens that remain this week.
    /// </summary>
    public required int Remaining
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("remaining");
        }
        init { this._rawData.Set("remaining", value); }
    }

    /// <summary>
    /// The start of the next week, Monday at 00:00 UTC. `used` then starts at 0 again.
    /// </summary>
    public required DateTimeOffset ResetsAt
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<DateTimeOffset>("resets_at");
        }
        init { this._rawData.Set("resets_at", value); }
    }

    /// <summary>
    /// The real test-mode screens that you used this week. A screen in progress also
    /// counts. A screen that returns an error does not count.
    /// </summary>
    public required int Used
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("used");
        }
        init { this._rawData.Set("used", value); }
    }

    /// <summary>
    /// The number of real test-mode screens for each week.
    /// </summary>
    public required int WeeklyLimit
    {
        get
        {
            this._rawData.Freeze();
            return this._rawData.GetNotNullStruct<int>("weekly_limit");
        }
        init { this._rawData.Set("weekly_limit", value); }
    }

    /// <inheritdoc/>
    public override void Validate()
    {
        _ = this.Remaining;
        _ = this.ResetsAt;
        _ = this.Used;
        _ = this.WeeklyLimit;
    }

    public TestScreens() { }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    public TestScreens(TestScreens testScreens)
        : base(testScreens) { }
#pragma warning restore CS8618

    public TestScreens(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }

#pragma warning disable CS8618
    [SetsRequiredMembers]
    TestScreens(FrozenDictionary<string, JsonElement> rawData)
    {
        this._rawData = new(rawData);
    }
#pragma warning restore CS8618

    /// <inheritdoc cref="TestScreensFromRaw.FromRawUnchecked"/>
    public static TestScreens FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData)
    {
        return new(FrozenDictionary.ToFrozenDictionary(rawData));
    }
}

class TestScreensFromRaw : IFromRawJson<TestScreens>
{
    /// <inheritdoc/>
    public TestScreens FromRawUnchecked(IReadOnlyDictionary<string, JsonElement> rawData) =>
        TestScreens.FromRawUnchecked(rawData);
}
