using DailyTray.Kitchen;

namespace DailyTray.UnitTests;

public class DriverTests
{
    // Why: release 8.1.0 crashed on schools 200 to 240.
    [Fact]
    public void Every_school_up_to_240_has_a_driver()
    {
        for (var school = 1; school <= OrderRules.Schools; school++)
        {
            Assert.NotEmpty(Drivers.ForSchool(school));
        }
    }

    // Why: invalid school numbers must fail with a clear error.
    [Theory]
    [InlineData(0)]
    [InlineData(OrderRules.Schools + 1)]
    public void Out_of_range_school_is_rejected(int school)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => Drivers.ForSchool(school));
    }
}
