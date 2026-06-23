using AlchemistWorkshop.Brewing;
using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Actions;

public class BrewPotionAction : ITurnAction
{
    private readonly List<Ingredient> ingredients;
    private readonly Recipe recipe;
    private readonly BrewingService brewingService;
    private readonly int timeCost;

    public BrewPotionAction(
        List<Ingredient> ingredients,
        Recipe recipe,
        BrewingService brewingService,
        int timeCost)
    {
        this.ingredients = ingredients;
        this.recipe = recipe;
        this.brewingService = brewingService;
        this.timeCost = timeCost;
    }

    public void Execute(GameState gameState)
    {
        if (!recipe.Matches(ingredients))
        {
            Console.WriteLine("Wybrane składniki nie pasują dokładnie do receptury.");
            return;
        }

        if (!gameState.Player.Inventory.HasIngredients(recipe.Requirements))
        {
            Console.WriteLine("Nie masz wymaganych składników w ekwipunku.");
            return;
        }

        Potion potion = brewingService.BrewPotion(ingredients, recipe);

        foreach (Ingredient ingredient in ingredients)
        {
            gameState.Player.Inventory.RemoveIngredient(ingredient);
        }

        gameState.Player.Inventory.AddPotion(potion);

        Console.WriteLine($"Uwarzono: {potion}");
    }

    public int GetTimeCost()
    {
        return timeCost;
    }
}