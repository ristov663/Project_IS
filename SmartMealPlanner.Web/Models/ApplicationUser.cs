using Microsoft.AspNetCore.Identity;

namespace SmartMealPlanner.Web.Models
{

    public class ApplicationUser : IdentityUser
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Address { get; set; }
        public int Age { get; set; }
        public string? Gender { get; set; }
        public double WeightKg { get; set; }
        public double HeightCm { get; set; }

        public ActivityLevel ActivityLevel { get; set; }
        public SkillLevel SkillLevel { get; set; }

        public DietaryRestriction DietaryRestriction { get; set; }

        public ICollection<MealPlan> MealPlans { get; set; } = new List<MealPlan>();
    }
}
