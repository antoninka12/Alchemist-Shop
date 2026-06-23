using AlchemistWorkshop.Game;

namespace AlchemistWorkshop.Actions;

public interface ITurnAction
{
    void Execute(GameState gameState);
    int GetTimeCost();
}