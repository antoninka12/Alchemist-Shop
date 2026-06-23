using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Orders;

public class OrderGenerator
{
    private readonly Random random = new();

    private readonly string[] customerNames =
    {
        "Helena",
        "Mag Eryk",
        "Zielarka Olga",
        "Strażniczka Mira",
        "Tajemniczy nieznajomy",
        "Kupiec Borwin",
        "Uzdrowicielka Lena"
    };

    public CustomerOrder GenerateOrder(List<Recipe> allRecipes, int currentDay)
    {
        Recipe recipe = ChooseRecipe(allRecipes, currentDay);

        int minQuality = GenerateMinQuality(currentDay);
        int rewardGold = GenerateRewardGold(minQuality, currentDay, recipe);
        int reputationReward = GenerateReputationReward(minQuality, currentDay);

        string customerName = customerNames[random.Next(customerNames.Length)];

        return new CustomerOrder(
            new Customer(customerName, recipe.ResultEffect),
            recipe.ResultEffect,
            minQuality,
            rewardGold,
            reputationReward
        );
    }

    private Recipe ChooseRecipe(List<Recipe> allRecipes, int currentDay)
    {
        // Czasem nadal pojawia się łatwe zamówienie.
        if (currentDay > 1 && random.Next(1, 101) <= 30)
        {
            return allRecipes[0];
        }

        int availableRecipesCount;

        if (currentDay <= 2)
        {
            availableRecipesCount = Math.Min(2, allRecipes.Count);
        }
        else if (currentDay <= 4)
        {
            availableRecipesCount = Math.Min(4, allRecipes.Count);
        }
        else
        {
            availableRecipesCount = allRecipes.Count;
        }

        int index = random.Next(0, availableRecipesCount);
        return allRecipes[index];
    }

    private int GenerateMinQuality(int currentDay)
    {
        if (currentDay <= 2)
        {
            return random.Next(50, 66); // 50-65
        }

        if (currentDay <= 4)
        {
            return random.Next(55, 76); // 55-75
        }

        return random.Next(60, 86); // 60-85
    }

    private int GenerateRewardGold(int minQuality, int currentDay, Recipe recipe)
    {
        int recipeDifficultyBonus = recipe.Requirements.Count * 5;
        return 20 + minQuality / 2 + currentDay * 5 + recipeDifficultyBonus;
    }

    private int GenerateReputationReward(int minQuality, int currentDay)
    {
        return 3 + currentDay + minQuality / 25;
    }
}