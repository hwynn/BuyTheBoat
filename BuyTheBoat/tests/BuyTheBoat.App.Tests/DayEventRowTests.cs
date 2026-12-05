using BuyTheBoat.Domain;
using Shouldly;

namespace BuyTheBoat.App.Tests;

// Which of the day's events get the ⚠ that says they're part of why the calendar flags the day.
public class DayEventRowTests
{
    private static readonly DateOnly Day = new(2026, 12, 3);

    private static BalanceSnapshot Snapshot(IReadOnlyList<ExpectedTransaction> transactions, IReadOnlyList<EarMarkEvent> earmarks, bool deallocation = false) =>
        new()
        {
            SnapshotDate = Day, FullAmount = null, ExpectedAmount = 0m, ExpectedFreeAmount = 0m, ExpectedUnpaidAmount = 0m,
            FundJars = [], ActualTransactions = [], ExpectedTransactions = transactions, EarMarkEvents = earmarks,
            IsDeallocationDay = deallocation,
        };

    private static DayDetailContext Context(bool wentShortToday = false, HashSet<int>? uncovered = null, HashSet<int>? floored = null) =>
        new()
        {
            Date = Day,
            JarLabels = new Dictionary<int, string>(),
            ShortfallsByFinanceId = new Dictionary<int, GoalShortfall>(),
            PatternsById = new Dictionary<int, FinancialPattern>(),
            EarmarkedIds = new HashSet<int>(),
            CushionTarget = 0m,
            WentShortToday = wentShortToday,
            UncoveredFinanceIds = uncovered ?? [],
            FlooredFinanceIds = floored ?? [],
        };

    private static ExpectedTransaction Payment(int financeId, decimal amount) =>
        new() { FinanceId = financeId, ExpectedAmount = amount, ExpectedDate = Day };

    private static EarMarkEvent SetAside(int financeId, decimal amount) =>
        new() { FinanceId = financeId, ExpectedAmount = amount, RepeatedEarmark = true, ExplicitAmount = null, EarmarkDate = Day };

    [Fact]
    public void Expenses_are_flagged_only_when_the_account_went_short_today()
    {
        var snapshot = Snapshot([Payment(1, -500m), Payment(2, 900m)], []);

        var shortToday = DayEventRow.From(snapshot, Context(wentShortToday: true));
        shortToday.Single(row => row.ChipKind == "Out").CausedWarning.ShouldBeTrue();
        shortToday.Single(row => row.ChipKind == "In").CausedWarning.ShouldBeFalse();

        DayEventRow.From(snapshot, Context(wentShortToday: false)).ShouldAllBe(row => !row.CausedWarning);
    }

    [Fact]
    public void Only_the_set_aside_that_could_not_be_covered_is_flagged_even_when_indented_under_a_paycheck()
    {
        var snapshot = Snapshot([Payment(9, 1000m)], [SetAside(1, 200m), SetAside(2, 300m)]);

        var rows = DayEventRow.From(snapshot, Context(uncovered: [2]));

        var asides = rows.Where(row => row.ChipKind == "Aside").ToList();
        asides.ShouldAllBe(row => row.Indented);
        asides.Count(row => row.CausedWarning).ShouldBe(1);
        asides.Single(row => row.CausedWarning).AmountText.ShouldBe("300.00");
    }

    [Fact]
    public void Money_pulled_back_from_jars_is_flagged()
    {
        var snapshot = Snapshot([], [new EarMarkEvent { FinanceId = 1, ExpectedAmount = -150m, RepeatedEarmark = false, ExplicitAmount = 0m, EarmarkDate = Day }], deallocation: true);

        DayEventRow.From(snapshot, Context()).Single().CausedWarning.ShouldBeTrue();
    }
}
