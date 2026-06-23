namespace AlchemistWorkshop.Models;

public class Recipe
{
    public string Name { get; }
    public string ResultPotionName { get; }
    public string ResultEffect { get; }
    public List<IngredientRequirement> Requirements { get; }

    public Recipe(
        string name,
        string resultPotionName,
        string resultEffect,
        List<IngredientRequirement> requirements)
    {
        Name = name;
        ResultPotionName = resultPotionName;
        ResultEffect = resultEffect;
        Requirements = requirements;
    }

   public bool Matches(List<Ingredient> ingredients)
{
    int requiredTotal = Requirements.Sum(oneRequirement => oneRequirement.Amount);

    if (ingredients.Count != requiredTotal)
    {
        return false;
    }

    foreach (IngredientRequirement requirement in Requirements)
    {
        int count = ingredients.Count(ingredient =>
            ingredient.Type == requirement.IngredientType);

        if (count != requirement.Amount)
        {
            return false;
        }
    }

    return true;
}

    public Potion CreatePotion(int quality)
    {
        int value = 10 + quality / 2;

        return new Potion(
            ResultPotionName,
            ResultEffect,
            quality,
            value
        );
    }

    public override string ToString()
    {
        string requirementsText = string.Join(", ", Requirements);
        return $"{Name} -> {ResultPotionName} | efekt: {ResultEffect} | wymagania: {requirementsText}";
    }
}