using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;
using AlchemistWorkshop.Orders;

namespace AlchemistWorkshop.Actions;

public class FulfillOrderAction : ITurnAction
{
    private readonly CustomerOrder order;
    private readonly Potion potion;

    public FulfillOrderAction(CustomerOrder order, Potion potion)
    {
        this.order = order;
        this.potion = potion;
    }

    public void Execute(GameState gameState)
    {
        bool fulfilled = order.Fulfill(gameState.Player, potion);

        if (fulfilled)
        {
            gameState.RemoveOrder(order);
        }
    }

    public int GetTimeCost()
    {
        return 1;
    }
}