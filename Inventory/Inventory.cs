using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Inventory;

public class Inventory
{
    private readonly List<Ingredient> ingredients = new List<Ingredient>();
    private readonly List<Potion> potions = new List<Potion>();

    public void AddIngredient(Ingredient ingredient)
    {
        ingredients.Add(ingredient);
    }

    public bool RemoveIngredient(Ingredient ingredient)
    {
        return ingredients.Remove(ingredient);
    }

    public void AddPotion(Potion potion)
    {
        potions.Add(potion);
    }

    public bool RemovePotion(Potion potion)
    {
        return potions.Remove(potion);
    }

    public bool HasIngredients(List<IngredientRequirement> requirements)
    {
        foreach (IngredientRequirement requirement in requirements)
        {
            int count = ingredients.Count(ingredient =>
                ingredient.Type == requirement.IngredientType);

            if (count < requirement.Amount)
            {
                return false;
            }
        }

        return true;
    }

    public List<Ingredient> GetIngredients()
    {
        return ingredients;
    }

    public List<Potion> GetPotions()
    {
        return potions;
    }
}