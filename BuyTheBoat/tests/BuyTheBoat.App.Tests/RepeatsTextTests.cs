using BuyTheBoat.Domain;
using Shouldly;

namespace BuyTheBoat.App.Tests;

public class RepeatsTextTests
{
    private static RecurrenceRule Rule(RecurrenceFrequency frequency, DateOnly start, int interval = 1,
        IReadOnlyList<DayOfWeek>? byDay = null, IReadOnlyList<int>? byMonthDay = null, int? count = null) =>
        RecurrenceRule.Create(new RecurrenceRuleOptions
        {
            Frequency = frequency,
            DtStart = start,
            Interval = interval,
            ByDay = byDay ?? [],
            ByMonthDay = byMonthDay ?? [],
            Until = count is null ? start.AddYears(2) : null,
            Count = count,
        });

    [Fact]
    public void Monthly_on_a_day_reads_as_that_day_of_each_month() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Monthly, new DateOnly(2026, 12, 12), byMonthDay: [12]))
            .ShouldBe("12th of each month");

    [Fact]
    public void Monthly_with_no_day_picked_uses_the_start_dates_day() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Monthly, new DateOnly(2026, 12, 22)))
            .ShouldBe("22nd of each month");

    [Fact]
    public void Monthly_on_two_days_every_other_month() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Monthly, new DateOnly(2026, 12, 1), interval: 2, byMonthDay: [15, 1]))
            .ShouldBe("1st and 15th of every other month");

    [Fact]
    public void Weekly_on_its_start_weekday_reads_as_every_that_day() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Weekly, new DateOnly(2026, 11, 27)))
            .ShouldBe("Every Friday");

    [Fact]
    public void Weekly_ignores_a_stray_day_of_month() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Weekly, new DateOnly(2026, 11, 27), byDay: [DayOfWeek.Friday], byMonthDay: [24]))
            .ShouldBe("Every Friday");

    [Fact]
    public void Biweekly_reads_as_every_other() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Weekly, new DateOnly(2026, 11, 27), interval: 2))
            .ShouldBe("Every other Friday");

    [Fact]
    public void Every_three_weeks_on_two_days() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Weekly, new DateOnly(2026, 11, 23), interval: 3, byDay: [DayOfWeek.Thursday, DayOfWeek.Monday]))
            .ShouldBe("Every 3 weeks on Monday and Thursday");

    [Fact]
    public void Yearly_reads_with_its_month_and_day() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Yearly, new DateOnly(2027, 3, 12)))
            .ShouldBe("Each year on Mar 12");

    [Fact]
    public void Daily_every_few_days() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Daily, new DateOnly(2026, 12, 1), interval: 3))
            .ShouldBe("Every 3 days");

    [Fact]
    public void A_single_occurrence_reads_as_one_time() =>
        RepeatsText.Describe(Rule(RecurrenceFrequency.Yearly, new DateOnly(2027, 6, 1), count: 1))
            .ShouldBe("One time");
}
