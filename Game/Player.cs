using AlchemistWorkshop.Inventory;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Game;

public class Player
{
    public int Gold { get; private set; }
    public Inventory.Inventory Inventory { get; }
    public RecipeBook RecipeBook { get; }
    public ReputationSystem ReputationSystem { get; }

    public Player(int startingGold)
    {
        Gold = startingGold;
        Inventory = new Inventory.Inventory();
        RecipeBook = new RecipeBook();
        ReputationSystem = new ReputationSystem();
    }

    public bool SpendGold(int amount)
    {
        if (amount < 0)
        {
            return false;
        }

        if (Gold < amount)
        {
            return false;
        }

        Gold -= amount;
        return true;
    }

    public void AddGold(int amount)
    {
        if (amount > 0)
        {
            Gold += amount;
        }
    }

    public override string ToString()
    {
        return $"Złoto: {Gold}, reputacja: {ReputationSystem}";
    }
}