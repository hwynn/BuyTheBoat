using BuyTheBoat.Domain;

namespace BuyTheBoat.App;

/// <summary>Plain-language readings of a repeat schedule for list columns, like "12th of each month" or "Every Friday"; start and end dates are left out.</summary>
public static class RepeatsText
{
    /// <summary>[CALC] Describes when a schedule repeats, in words a list column can show: "One time", "Every Friday", "1st and 15th of each month", "Each year on Mar 12".</summary>
    /// <param name="rule">The schedule to describe.</param>
    public static string Describe(RecurrenceRule rule)
    {
        if (rule.GetOccurrences().Count == 1)
        {
            return "One time";
        }

        return rule.Frequency switch
        {
            RecurrenceFrequency.Daily => rule.Interval == 1 ? "Every day" : $"Every {rule.Interval} days",
            RecurrenceFrequency.Weekly => DescribeWeekly(rule),
            RecurrenceFrequency.Monthly => DescribeMonthly(rule),
            _ => DescribeYearly(rule),
        };
    }

    /// <summary>[CALC] "Every Friday", "Every other Friday", "Every 3 weeks on Monday and Thursday".</summary>
    private static string DescribeWeekly(RecurrenceRule rule)
    {
        // With no days picked, the rule repeats on its start date's weekday (RFC 5545).
        var days = JoinWithAnd(Weekdays(rule).Select(day => day.ToString()));
        return rule.Interval switch
        {
            1 => $"Every {days}",
            2 => $"Every other {days}",
            _ => $"Every {rule.Interval} weeks on {days}",
        };
    }

    /// <summary>[CALC] "12th of each month", "1st and 15th of every other month", or "Every Friday, each month" when it repeats on weekdays.</summary>
    private static string DescribeMonthly(RecurrenceRule rule)
    {
        var which = rule.Interval switch
        {
            1 => "each month",
            2 => "every other month",
            _ => $"every {rule.Interval} months",
        };

        if (rule.ByMonthDay.Count == 0 && rule.ByDay.Count > 0)
        {
            return $"Every {JoinWithAnd(rule.ByDay.Select(day => day.ToString()))}, {which}";
        }

        return $"{JoinWithAnd(MonthDays(rule).Select(Ordinal))} of {which}";
    }

    /// <summary>[CALC] "Each year on Mar 12", or "Every 2 years on Mar 12".</summary>
    private static string DescribeYearly(RecurrenceRule rule)
    {
        var day = MonthDays(rule)[0];
        var date = $"{rule.DtStart:MMM} {day}";
        return rule.Interval == 1 ? $"Each year on {date}" : $"Every {rule.Interval} years on {date}";
    }

    /// <summary>[CALC] The weekdays a weekly rule lands on, Sunday first; its start date's weekday when none are picked.</summary>
    private static IReadOnlyList<DayOfWeek> Weekdays(RecurrenceRule rule) =>
        rule.ByDay.Count > 0 ? rule.ByDay.Order().ToList() : [rule.DtStart.DayOfWeek];

    /// <summary>[CALC] The days of the month a rule lands on, smallest first; its start date's day when none are picked.</summary>
    private static IReadOnlyList<int> MonthDays(RecurrenceRule rule) =>
        rule.ByMonthDay.Count > 0 ? rule.ByMonthDay.Order().ToList() : [rule.DtStart.Day];

    /// <summary>[CALC] Turns a day number into "1st", "2nd", "3rd", "12th", "22nd".</summary>
    private static string Ordinal(int day)
    {
        var suffix = (day % 100) is 11 or 12 or 13
            ? "th"
            : (day % 10) switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" };
        return $"{day}{suffix}";
    }

    /// <summary>[CALC] Joins words as "A", "A and B", or "A, B and C".</summary>
    private static string JoinWithAnd(IEnumerable<string> words)
    {
        var list = words.ToList();
        return list.Count <= 1
            ? string.Concat(list)
            : $"{string.Join(", ", list.Take(list.Count - 1))} and {list[^1]}";
    }
}
