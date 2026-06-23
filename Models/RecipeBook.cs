namespace AlchemistWorkshop.Models;

public class RecipeBook
{
    private readonly List<Recipe> recipes = new List<Recipe>(); /*od razu tworzy pustą listę w miejscu deklaracji*/

    public void AddRecipe(Recipe recipe)
    {
        if (!HasRecipe(recipe))
        {
            recipes.Add(recipe);
        }
    }

    public bool HasRecipe(Recipe recipe)
    {
        return recipes.Any(existingRecipe => existingRecipe.Name == recipe.Name);
    }

    public List<Recipe> GetRecipes()
    {
        return recipes;
    }
}