namespace SmartMealPlanner.Web.Models
{
    public class CartItem
    {
        public Guid Id { get; set; }

        public Guid ShoppingCartId { get; set; }
        public ShoppingCart? ShoppingCart { get; set; }

        public Guid MealPlanId { get; set; }
        public MealPlan? MealPlan { get; set; }

        public double Quantity { get; set; }
    }
}
