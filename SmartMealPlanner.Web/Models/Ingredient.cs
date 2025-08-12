namespace SmartMealPlanner.Web.Models
{
    public class Ingredient
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public double Quantity { get; set; }
        public string? Unit { get; set; }

        public double Calories { get; set; }
        public double Proteins { get; set; }
        public double Carbohydrates { get; set; }
        public double Fats { get; set; }

        public Guid RecipeId { get; set; }
        public Recipe? Recipe { get; set; }
    }
}
