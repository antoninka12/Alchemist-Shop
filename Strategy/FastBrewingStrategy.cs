using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Brewing;

public class FastBrewingStrategy : IBrewingStrategy
{
    private readonly Random random = new();

    public Potion Brew(List<Ingredient> ingredients, Recipe recipe)
    {
        if (!recipe.Matches(ingredients))
        {
            return new Potion("Nieudana mikstura", "None", 0, 0);
        }

        int quality = CalculateQuality();

        return recipe.CreatePotion(quality);
    }

    private int CalculateQuality()
    {
        int chance = random.Next(1, 101); // 1-100

        if (chance <= 3)
        {
            return 90; // mała szansa, że mimo pośpiechu wyjdzie bardzo dobrze
        }

        return random.Next(45, 66); // 45-65
    }
}