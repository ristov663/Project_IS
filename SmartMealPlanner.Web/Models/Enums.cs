namespace SmartMealPlanner.Web.Models;
public enum MealType
{
    Breakfast,
    Lunch,
    Dinner,
    Snack
}

public enum CuisineType
{
    Italian,
    Chinese,
    Indian,
    Mediterranean,
    Mexican,
    American,
    French,
    Balkan,
    Other
}

public enum DietaryRestriction
{
    None,
    Vegetarian,
    Vegan,
    GlutenFree,
    DairyFree,
    Keto,
    Paleo,
    Halal,
    Kosher
}

public enum SkillLevel
{
    Beginner,
    Intermediate,
    Advanced,
    Expert
}

public enum ActivityLevel
{
    Low,
    Medium,
    High,
    VeryHigh
}
