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

    [Fact]
    public void An_order_needs_at_least_one_lunch()
    {
        var empty = new NewOrder(School: 17, Lunches: 0);
        var small = new NewOrder(School: 17, Lunches: 1);

        Assert.Equal("Order from 1 to 600 lunches.", OrderRules.Problem(empty));
        Assert.Null(OrderRules.Problem(small));
    }
}
