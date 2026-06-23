using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Brewing;

public class ClassicBrewingStrategy : IBrewingStrategy
{
   
    private readonly Random random = new();

    public Potion Brew(List<Ingredient> ingredients, Recipe recipe)
    {
        /*to sprawdzenie nie powinno być nigdy potrzebne bo jest juz w BrewAction, ale dla pewnosci i ewentualnych rozszerzen*/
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
            return 100; // 3% szansy na idealną miksturę
        }

        if (chance < 10) // 6% szans na przedzial 80-99
        {
            return random.Next(80,100);
        }

        if(chance < 95)
        {
             return random.Next(70, 81); // 70-80
        }

        return random.Next(1,70);
       
    }

}