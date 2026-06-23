using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Shop;

public class Shop
{
    private readonly List<IPurchasable> items = new List<IPurchasable>();

    public Shop(List<IPurchasable> startingItems)
    {
        items = startingItems;
    }

    public List<IPurchasable> GetItems()
    {
        return items;
    } /*used in ConsoleUI*/

    public void ShowItems()
    {
        if (items.Count == 0)
        {
            Console.WriteLine("Sklep jest pusty.");
            return;
        }

        Console.WriteLine("Dostępne przedmioty w sklepie:");

        for (int i = 0; i < items.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {items[i]}");
        }
    }

    public bool Buy(IPurchasable item, Player player)
    {
        int price = item.GetPrice();

        if (!player.SpendGold(price))
        {
            Console.WriteLine("Nie masz wystarczająco złota.");
            return false;
        }

        if (item is Ingredient ingredient)
        {
            player.Inventory.AddIngredient(ingredient);
            Console.WriteLine($"Kupiono składnik: {ingredient.Name}");
            return true;
        }

        Console.WriteLine("Nie można kupić tego przedmiotu.");
        return false;
    }
}