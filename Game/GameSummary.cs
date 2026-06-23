namespace AlchemistWorkshop.Game;

public class GameSummary
{
    public string Generate(GameState gameState)
    {
        Player player = gameState.Player;

        int ingredientCount = player.Inventory.GetIngredients().Count;
        int potionCount = player.Inventory.GetPotions().Count;
        int recipeCount = player.RecipeBook.GetRecipes().Count;
        int orderCount = gameState.Orders.Count;
        int potionsValue = player.Inventory.GetPotions().Sum(potion => potion.Value);

        return
            "=== Podsumowanie gry ===\n" +
            $"Dni rozegrane: {gameState.MaxDays}\n" +
            $"Złoto: {player.Gold}\n" +
            $"Reputacja: {player.ReputationSystem.Reputation} ({player.ReputationSystem.GetLevel()})\n" +
            $"Pozostałe składniki: {ingredientCount}\n" +
            $"Pozostałe mikstury: {potionCount}\n" +
            $"Łączna wartość pozostałych mikstur: {potionsValue}\n" +
            $"Odkryte receptury: {recipeCount}\n" +
            $"Niewykonane zamówienia: {orderCount}\n";
    }
}