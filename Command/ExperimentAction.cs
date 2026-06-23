using AlchemistWorkshop.Brewing;
using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;


namespace AlchemistWorkshop.Actions;

public class ExperimentAction : ITurnAction
{
    private readonly List<Ingredient> ingredients;

    public ExperimentAction(List<Ingredient> ingredients)
    {
        this.ingredients = ingredients;
    }

    public void Execute(GameState gameState)
    {
        Recipe? matchedRecipe = FindMatchingRecipe(gameState);

        if (matchedRecipe == null)
        {
            Console.WriteLine("Eksperyment nieudany. Składniki nie pasują do żadnej receptury.");

            foreach (Ingredient ingredient in ingredients)
            {
                gameState.Player.Inventory.RemoveIngredient(ingredient);
            }

            return;
        }

        if (!gameState.Player.RecipeBook.HasRecipe(matchedRecipe))
        {
            gameState.Player.RecipeBook.AddRecipe(matchedRecipe);
            Console.WriteLine($"Odkryto nową recepturę: {matchedRecipe.Name}!");
        }
        else
        {
            Console.WriteLine($"Ta receptura jest już znana: {matchedRecipe.Name}.");
        }
        BrewingService brewingService = new BrewingService(new ExperimentalBrewingStrategy());

        Potion potion = brewingService.BrewPotion(ingredients, matchedRecipe);

        foreach (Ingredient ingredient in ingredients)
        {
            gameState.Player.Inventory.RemoveIngredient(ingredient);
        }

        if (potion.Quality > 0)
        {
            gameState.Player.Inventory.AddPotion(potion);
            Console.WriteLine($"Eksperyment zakończony. Powstała mikstura: {potion}");
        }
        else
        {
            Console.WriteLine("Eksperyment zakończył się niepowodzeniem. Nie powstała użyteczna mikstura.");
        }
    }

    public int GetTimeCost()
    {
        return 2;
    }

    private Recipe? FindMatchingRecipe(GameState gameState)
    {
        foreach (Recipe recipe in gameState.AllRecipes)
        {
            if (recipe.Matches(ingredients))
            {
                return recipe;
            }
        }

        return null;
    }
}