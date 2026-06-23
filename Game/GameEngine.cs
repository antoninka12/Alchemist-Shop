using AlchemistWorkshop.Actions;
using AlchemistWorkshop.Orders;

namespace AlchemistWorkshop.Game;

public class GameEngine
{
    public GameState GameState { get; }
    public TurnManager TurnManager { get; }

    private readonly OrderGenerator orderGenerator;
    private readonly int maxOrders;

    public GameEngine(
        GameState gameState,
        TurnManager turnManager,
        OrderGenerator orderGenerator,
        int maxOrders)
    {
        GameState = gameState;
        TurnManager = turnManager;
        this.orderGenerator = orderGenerator;
        this.maxOrders = maxOrders;
    }

    public void StartGame()
    {
        Console.WriteLine("Witaj w grze: Warsztat Alchemika!");
        Console.WriteLine($"Dzień {GameState.CurrentDay}/{GameState.MaxDays}");
        Console.WriteLine();
    }

    public bool AddAction(ITurnAction action)
    {
        return TurnManager.AddAction(action);
    }

    public void ExecuteTurnActions()
    {
        TurnManager.ExecuteActions(GameState);
    }

    public void NextDay()
    {
        GameState.NextDay();
        TurnManager.ResetTurn();

        if (!IsGameOver())
        {
            GenerateOrdersForNewDay();

            Console.WriteLine();
            Console.WriteLine($"Rozpoczyna się dzień {GameState.CurrentDay}/{GameState.MaxDays}.");
        }
    }

    public bool IsGameOver()
    {
        return GameState.CurrentDay > GameState.MaxDays;
    }

    private void GenerateOrdersForNewDay()
    {
        while (GameState.Orders.Count < maxOrders)
        {
            CustomerOrder newOrder = orderGenerator.GenerateOrder(
                GameState.AllRecipes,
                GameState.CurrentDay
            );

            GameState.AddOrder(newOrder);
        }
    }
}