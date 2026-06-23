using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Brewing;

public interface IBrewingStrategy
{
    Potion Brew(List<Ingredient> ingredients, Recipe recipe);
}