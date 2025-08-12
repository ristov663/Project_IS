namespace SmartMealPlanner.Web.Models
{

    public class MealPlan
    {
        public Guid Id { get; set; }
        public DateTime Date { get; set; }
        public MealType MealType { get; set; }

        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public Guid RecipeId { get; set; }
        public Recipe? Recipe { get; set; }
    }
}
