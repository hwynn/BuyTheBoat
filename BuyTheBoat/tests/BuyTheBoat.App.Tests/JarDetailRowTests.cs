using BuyTheBoat.Domain;
using Shouldly;

namespace BuyTheBoat.App.Tests;

public class JarDetailRowTests
{
    private static readonly DateOnly Day = new(2026, 12, 3);

    private static FinancialPattern TransferOut() => FinancialPattern.Create(new FinancialPatternOptions
    {
        FinanceId = 4,
        Source = "Transfer to Bill Pool",
        Amount = -2000m,
        Mandatory = false,
        DatePattern = RecurrenceRule.Create(new RecurrenceRuleOptions
        {
            Frequency = RecurrenceFrequency.Monthly,
            ByMonthDay = [10],
            DtStart = new DateOnly(2026, 12, 10),
            Until = new DateOnly(2027, 6, 10),
        }),
    });

    private static JarDetailRow RowFor(FinancialPattern pattern, decimal saved, decimal milestone) =>
        JarDetailRow.From(
            new FundJar { FinanceId = pattern.FinanceId, CurrentAmount = null, ExpectedAmount = saved, MilestoneAmount = milestone },
            new BalanceSnapshot { SnapshotDate = Day, FullAmount = null, ExpectedAmount = 1706m, ExpectedFreeAmount = 0m, ExpectedUnpaidAmount = 0m, FundJars = [], ActualTransactions = [], ExpectedTransactions = [], EarMarkEvents = [] },
            new DayDetailContext
            {
                Date = Day,
                JarLabels = new Dictionary<int, string>(),
                ShortfallsByFinanceId = new Dictionary<int, GoalShortfall>(),
                PatternsById = new Dictionary<int, FinancialPattern> { [pattern.FinanceId] = pattern },
                EarmarkedIds = new HashSet<int> { pattern.FinanceId },
                CushionTarget = 0m,
            });

    [Fact]
    public void A_goal_jar_below_its_milestone_reads_as_behind_by_the_difference()
    {
        var row = RowFor(TransferOut(), saved: 1706m, milestone: 2000m);

        row.StatusKind.ShouldBe("Behind");
        row.StatusText.ShouldBe("Behind 294");
    }

    [Fact]
    public void A_goal_jar_at_its_milestone_reads_as_on_track()
    {
        var row = RowFor(TransferOut(), saved: 2000m, milestone: 2000m);

        row.StatusKind.ShouldBe("OnTrack");
        row.StatusText.ShouldBe("On track");
    }
}
