namespace SmartMealPlanner.Web.Models
{
    public class Recipe
    {
        public Guid Id { get; set; }
        public string? Title { get; set; }
        public string? ImageUrl { get; set; }
        public string? Instructions { get; set; }
        public int? PreparationTimeInMinutes { get; set; }
        public int? CookingTimeInMinutes { get; set; }
        public int? Calories { get; set; }

        public CuisineType CuisineType { get; set; }
        public DietaryRestriction DietaryRestriction { get; set; }
        public SkillLevel SkillLevel { get; set; }

        public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();
        public ICollection<MealPlan> MealPlans { get; set; } = new List<MealPlan>();
    }
}
