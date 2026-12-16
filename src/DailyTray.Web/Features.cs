using Microsoft.FeatureManagement;
using Microsoft.FeatureManagement.FeatureFilters;

namespace DailyTray.Web;

// Answers one question: does this school see this new feature already?
public class Features(IVariantFeatureManagerSnapshot flags)
{
    public async Task<bool> IsOnFor(string feature, int school)
    {
        var who = new TargetingContext { UserId = $"school-{school:D3}" };
        return await flags.IsEnabledAsync(feature, who);
    }
}
