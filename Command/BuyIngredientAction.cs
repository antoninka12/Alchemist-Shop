using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Actions;

public class BuyIngredientAction : ITurnAction
{
    private readonly Ingredient ingredient;
    private readonly int quantity; //ilość

    public BuyIngredientAction(Ingredient ingredient, int quantity)
    {
        this.ingredient = ingredient;
        this.quantity = quantity;
    }

    public void Execute(GameState gameState)
    {
        for (int i = 0; i < quantity; i++)
        {
            bool bought = gameState.Shop.Buy(ingredient, gameState.Player);

            if (!bought)
            {
                break;
            }
        }
    }

    public int GetTimeCost()
    {
        return 1;
    }
}