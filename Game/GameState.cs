using AlchemistWorkshop.Orders;
using AlchemistWorkshop.Shop;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Game;

public class GameState
{
    public Player Player { get; }
    public int CurrentDay { get; private set; }
    public int MaxDays { get; }
    public List<CustomerOrder> Orders { get; }
    public Shop.Shop Shop { get; }
    public List<Recipe> AllRecipes { get; }

    public GameState(
        Player player,
        int maxDays,
        List<CustomerOrder> orders,
        Shop.Shop shop,
        List<Recipe> allRecipes)
    {
        Player = player;
        CurrentDay = 1;
        MaxDays = maxDays;
        Orders = orders;
        Shop = shop;
        AllRecipes = allRecipes;
    }

    public void NextDay()
    {
        CurrentDay++;
    }

    public void RemoveOrder(CustomerOrder order)
    {
        Orders.Remove(order);
    }
    public void AddOrder(CustomerOrder order)
    {
        Orders.Add(order);
    }
}