namespace AlchemistWorkshop.Models;

/*used in Recipe*/
public class IngredientRequirement
{
    public IngredientType IngredientType { get; }
    public int Amount { get; }

    public IngredientRequirement(IngredientType ingredientType, int amount)
    {
        IngredientType = ingredientType;
        Amount = amount;
    }

    public override string ToString()
    {
        return $"{IngredientType} x{Amount}";
    }
}