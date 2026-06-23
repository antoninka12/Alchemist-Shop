using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Brewing;

public class BrewingService
{
    public IBrewingStrategy Strategy { get; private set; }

    public BrewingService(IBrewingStrategy strategy)
    {
        Strategy = strategy;
    }

    public Potion BrewPotion(List<Ingredient> ingredients, Recipe recipe)
    {
        return Strategy.Brew(ingredients, recipe);
    }
     public void SetStrategy(IBrewingStrategy strategy)
    {
        Strategy = strategy;
    }
}


