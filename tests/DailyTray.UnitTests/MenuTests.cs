using DailyTray.Kitchen;

namespace DailyTray.UnitTests;

public class MenuTests
{
    // Why: schools with a child who cannot eat sesame must not see those dishes offered.
    [Fact]
    public void Leaving_out_sesame_removes_the_dish_with_tahini()
    {
        var menu = MenuBook.ForSchool(1).Without("Sesame");

        Assert.DoesNotContain(menu.Dishes, d => d.Name == "Falafel wrap");
    }

    // Why: the filter must only remove the dishes with the warning, not the rest of the menu.
    [Fact]
    public void Leaving_out_sesame_keeps_the_dishes_without_it()
    {
        var menu = MenuBook.ForSchool(1).Without("Sesame");

        Assert.Equal(["Tomato soup", "Yogurt with berries"], menu.Dishes.Select(d => d.Name));
    }

    // Why: the warning names come from the page, so a lower-case name must still filter the dish.
    [Fact]
    public void Leaving_out_a_warning_ignores_the_case_of_its_name()
    {
        var menu = MenuBook.ForSchool(1).Without("sesame");

        Assert.DoesNotContain(menu.Dishes, d => d.Name == "Falafel wrap");
    }
}
