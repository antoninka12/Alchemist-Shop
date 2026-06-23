using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Brewing;

public class ExperimentalBrewingStrategy : IBrewingStrategy
{
    private readonly Random random = new();

    public Potion Brew(List<Ingredient> ingredients, Recipe recipe)
    {
        if (!recipe.Matches(ingredients))
        {
            return new Potion("Nieudana mikstura", "None", 0, 0);
        }

        int quality = CalculateQuality();

        if (quality == 0)
        {
            return new Potion("Nieudana mikstura", "None", 0, 0);
        }

        return recipe.CreatePotion(quality);
    }

    private int CalculateQuality()
    {
        int chance = random.Next(1, 101); // 1-100

        if (chance <= 15)
        {
            return 0; // 15% szansy na porażkę
        }

        if (chance <= 35)
        {
            return random.Next(30, 51); // 20% szansy na słabą miksturę
        }

        if (chance <= 85)
        {
            return random.Next(60, 86); // 50% szansy na dobrą miksturę
        }

        return random.Next(90, 101); // 15% szansy na bardzo dobrą miksturę
    }
}