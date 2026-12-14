using Microsoft.AspNetCore.Identity;

namespace EmbraceInnerCritic.Api.Models;

public sealed class ApplicationUser : IdentityUser
{
    public string CriticName { get; set; } = "山姆";
    public int DiaryEntryCount { get; set; }
    public int StrengthEntryCount { get; set; }
    public DateTimeOffset? StrengthsPurchasedAt { get; set; }
    public ICollection<DiaryEntry> DiaryEntries { get; } = new List<DiaryEntry>();
}
