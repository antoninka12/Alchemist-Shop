using System.Text;
using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;
using AlchemistWorkshop.Orders;
using AlchemistWorkshop.Shop;

using GameShop = AlchemistWorkshop.Shop.Shop;

Console.OutputEncoding = Encoding.UTF8;

List<Recipe> allRecipes = CreateAllRecipes();
List<CustomerOrder> orders = CreateStartingOrders(allRecipes);
GameShop shop = CreateShop();

Player player = new Player(startingGold: 100);

//jedna receptura na start
player.RecipeBook.AddRecipe(allRecipes[0]);

GameState gameState = new GameState(
    player,
    maxDays: 7,
    orders,
    shop,
    allRecipes
);

TurnManager turnManager = new TurnManager(maxTimePerDay: 5);
OrderGenerator orderGenerator = new OrderGenerator();

GameEngine gameEngine = new GameEngine(
    gameState,
    turnManager,
    orderGenerator,
    maxOrders: 4
);

ConsoleUI consoleUI = new ConsoleUI(gameEngine);

consoleUI.Run();

static List<Recipe> CreateAllRecipes()
{
    return new List<Recipe>
    {
        new Recipe(
            "Receptura mikstury leczenia",
            "Mikstura leczenia",
            "Healing",
            new List<IngredientRequirement>
            {
                new IngredientRequirement(IngredientType.Herb, 1),
                new IngredientRequirement(IngredientType.Liquid, 1)
            }
        ),

        new Recipe(
            "Receptura mikstury many",
            "Mikstura many",
            "Mana",
            new List<IngredientRequirement>
            {
                new IngredientRequirement(IngredientType.Crystal, 1),
                new IngredientRequirement(IngredientType.Liquid, 1)
            }
        ),

        new Recipe(
            "Receptura trucizny",
            "Trucizna",
            "Poison",
            new List<IngredientRequirement>
            {
                new IngredientRequirement(IngredientType.Mushroom, 1),
                new IngredientRequirement(IngredientType.Mineral, 1)
            }
        ),

        new Recipe(
            "Receptura mikstury siły",
            "Mikstura siły",
            "Strength",
            new List<IngredientRequirement>
            {
                new IngredientRequirement(IngredientType.Herb, 1),
                new IngredientRequirement(IngredientType.Crystal, 1),
                new IngredientRequirement(IngredientType.Mineral, 1)
            }
        ),

        new Recipe(
            "Receptura mikstury snu",
            "Mikstura snu",
            "Sleep",
            new List<IngredientRequirement>
            {
                new IngredientRequirement(IngredientType.Mushroom, 2),
                new IngredientRequirement(IngredientType.Liquid, 1)
            }
        )
    };
}

static GameShop CreateShop()
{
    List<IPurchasable> items = new List<IPurchasable>
    {
        new Ingredient("Mandragora", IngredientType.Herb, 12),
        new Ingredient("Mięta księżycowa", IngredientType.Herb, 10),
        new Ingredient("Czerwony grzyb", IngredientType.Mushroom, 9),
        new Ingredient("Cień pieczarki", IngredientType.Mushroom, 11),
        new Ingredient("Kryształ many", IngredientType.Crystal, 18),
        new Ingredient("Odłamek ametystu", IngredientType.Crystal, 16),
        new Ingredient("Woda źródlana", IngredientType.Liquid, 6),
        new Ingredient("Rosa poranna", IngredientType.Liquid, 8),
        new Ingredient("Sól alchemiczna", IngredientType.Mineral, 7),
        new Ingredient("Pył kamienny", IngredientType.Mineral, 9)
    };

    return new GameShop(items);
}

static List<CustomerOrder> CreateStartingOrders(List<Recipe> allRecipes)
{
    Recipe knownRecipe = allRecipes[0];   // Healing - znana
    Recipe unknownRecipe = allRecipes[1]; // Mana - odkrycie

    return new List<CustomerOrder>
    {
        new CustomerOrder(
            new Customer("Helena", knownRecipe.ResultEffect),
            knownRecipe.ResultEffect,
            minQuality: 55,
            rewardGold: 30,
            reputationReward: 4
        ),

        new CustomerOrder(
            new Customer("Mag Eryk", unknownRecipe.ResultEffect),
            unknownRecipe.ResultEffect,
            minQuality: 60,
            rewardGold: 42,
            reputationReward: 6
        )
    };
}