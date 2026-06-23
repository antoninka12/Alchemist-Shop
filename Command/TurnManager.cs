using AlchemistWorkshop.Actions;

namespace AlchemistWorkshop.Game;

public class TurnManager
{
    private readonly List<ITurnAction> actions = new();

    public int MaxTimePerDay { get; }
    public int UsedTime { get; private set; }

    public TurnManager(int maxTimePerDay)
    {
        MaxTimePerDay = maxTimePerDay;
        UsedTime = 0;
    }

    public bool AddAction(ITurnAction action)
    {
        if (UsedTime + action.GetTimeCost() > MaxTimePerDay)
        {
            Console.WriteLine("Nie masz już wystarczająco czasu w tym dniu.");
            return false;
        }

        actions.Add(action);
        UsedTime += action.GetTimeCost();
        return true;
    }

    public void ExecuteActions(GameState gameState)
    {
        foreach (ITurnAction action in actions)
        {
            action.Execute(gameState);
        }

        actions.Clear();
    }

    public void ResetTurn()
    {
        actions.Clear();
        UsedTime = 0;
    }

    public int GetRemainingTime()
    {
        return MaxTimePerDay - UsedTime;
    }
}