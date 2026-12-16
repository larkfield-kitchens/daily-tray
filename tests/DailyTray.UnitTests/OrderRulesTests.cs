using DailyTray.Kitchen;

namespace DailyTray.UnitTests;

public class OrderRulesTests
{
    [Fact]
    public void An_order_at_nine_is_for_today()
    {
        var tuesdayMorning = new DateTime(2026, 9, 15, 9, 0, 0);

        var day = OrderRules.LunchDay(tuesdayMorning);

        Assert.Equal(new DateOnly(2026, 9, 15), day);
    }

    [Fact]
    public void An_order_in_the_afternoon_is_for_tomorrow()
    {
        var tuesdayAfternoon = new DateTime(2026, 9, 15, 14, 0, 0);

        var day = OrderRules.LunchDay(tuesdayAfternoon);

        Assert.Equal(new DateOnly(2026, 9, 16), day);
    }

    // Why: protects the kitchen from cooking on the weekend, so a Friday afternoon order goes to Monday.
    [Fact]
    public void An_order_on_friday_afternoon_is_for_monday()
    {
        var fridayAfternoon = new DateTime(2026, 9, 18, 14, 0, 0);

        var day = OrderRules.LunchDay(fridayAfternoon);

        Assert.Equal(new DateOnly(2026, 9, 21), day);
    }

    [Fact]
    public void An_order_needs_at_least_one_lunch()
    {
        var empty = new NewOrder(School: 17, Lunches: 0);
        var small = new NewOrder(School: 17, Lunches: 1);

        Assert.Equal("Order from 1 to 600 lunches.", OrderRules.Problem(empty));
        Assert.Null(OrderRules.Problem(small));
    }

    // Why: the kitchen would cook for children who are not there.
    [Fact]
    public void Not_more_lunches_without_sesame_than_lunches()
    {
        var wrong = new NewOrder(School: 17, Lunches: 10, SesameFree: 11);

        Assert.NotNull(OrderRules.Problem(wrong));
    }
}
