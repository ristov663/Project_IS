namespace SmartMealPlanner.Web.Models
{
    public class UserPreferences
    {
        public Guid Id { get; set; }
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public List<CuisineType> FavoriteCuisines { get; set; } = new List<CuisineType>();
        public List<MealType> PreferredMealTypes { get; set; } = new List<MealType>();
        public bool LikesSpicyFood { get; set; }
        public bool HasMicrowave { get; set; }
        public bool PrefersQuickMeals { get; set; }
    }
}
