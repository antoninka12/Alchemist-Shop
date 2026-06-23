using AlchemistWorkshop.Actions;
using AlchemistWorkshop.Brewing;
using AlchemistWorkshop.Models;
using AlchemistWorkshop.Orders;
using AlchemistWorkshop.Shop;

namespace AlchemistWorkshop.Game;

public class ConsoleUI
{
    private readonly GameEngine gameEngine;

    public ConsoleUI(GameEngine gameEngine)
    {
        this.gameEngine = gameEngine;
    }

    public void Run()
    {
        gameEngine.StartGame();

        while (!gameEngine.IsGameOver())
        {
            Console.WriteLine();
            ShowMenu();

            int choice = ReadChoice();

            switch (choice)
            {
                case 1:
                    DisplayState();
                    break;

                case 2:
                    ShowInventory();
                    break;

                case 3:
                    HandleShop();
                    break;

                case 4:
                    HandleBrewing();
                    break;

                case 5:
                    HandleExperiment();
                    break;

                case 6:
                    HandleOrders();
                    break;

                case 7:
                    gameEngine.NextDay();
                    break;

                case 0:
                    Console.WriteLine("Zakończono grę.");
                    return;

                default:
                    Console.WriteLine("Nieznana opcja.");
                    break;
            }
        }

       Console.WriteLine();
        Console.WriteLine("Gra zakończona.");

        GameSummary summary = new GameSummary();
        Console.WriteLine(summary.Generate(gameEngine.GameState));
        }

    public void ShowMenu()
    {
        Console.WriteLine("=== Warsztat Alchemika ===");
        Console.WriteLine($"Dzień: {gameEngine.GameState.CurrentDay}/{gameEngine.GameState.MaxDays}");
        Console.WriteLine($"Pozostały czas: {gameEngine.TurnManager.GetRemainingTime()}");
        Console.WriteLine();
        Console.WriteLine("1. Pokaż stan gracza");
        Console.WriteLine("2. Pokaż ekwipunek");
        Console.WriteLine("3. Sklep");
        Console.WriteLine("4. Uwarz miksturę ze znanej receptury");
        Console.WriteLine("5. Eksperymentuj");
        Console.WriteLine("6. Zamówienia");
        Console.WriteLine("7. Zakończ dzień");
        Console.WriteLine("0. Wyjdź");
        Console.Write("Wybór: ");
    }

    public int ReadChoice()
    {
        string? input = Console.ReadLine();

        if (int.TryParse(input, out int choice))
        {
            return choice;
        }

        return -1;
    }

    public void DisplayState()
    {
        Player player = gameEngine.GameState.Player;

        Console.WriteLine();
        Console.WriteLine("=== Stan gracza ===");
        Console.WriteLine($"Złoto: {player.Gold}");
        Console.WriteLine($"Reputacja: {player.ReputationSystem}");
        Console.WriteLine($"Znane receptury: {player.RecipeBook.GetRecipes().Count}");
        Console.WriteLine($"Składniki: {player.Inventory.GetIngredients().Count}");
        Console.WriteLine($"Mikstury: {player.Inventory.GetPotions().Count}");
    }

    private void ShowInventory()
    {
        Player player = gameEngine.GameState.Player;

        Console.WriteLine();
        Console.WriteLine("=== Składniki ===");

        List<Ingredient> ingredients = player.Inventory.GetIngredients();

        if (ingredients.Count == 0)
        {
            Console.WriteLine("Brak składników.");
        }
        else
        {
            for (int i = 0; i < ingredients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {ingredients[i]}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("=== Mikstury ===");

        List<Potion> potions = player.Inventory.GetPotions();

        if (potions.Count == 0)
        {
            Console.WriteLine("Brak mikstur.");
        }
        else
        {
            for (int i = 0; i < potions.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {potions[i]}");
            }
        }
    }

    private void HandleShop()
    {
        Console.WriteLine();
        gameEngine.GameState.Shop.ShowItems();

        List<IPurchasable> items = gameEngine.GameState.Shop.GetItems();

        if (items.Count == 0)
        {
            return;
        }

        Console.Write("Wybierz numer przedmiotu do kupienia: ");
        int index = ReadChoice() - 1;

        if (index < 0 || index >= items.Count)
        {
            Console.WriteLine("Niepoprawny wybór.");
            return;
        }

        if (items[index] is not Ingredient ingredient)
        {
            Console.WriteLine("Ten przedmiot nie jest składnikiem.");
            return;
        }

        Console.Write("Ile sztuk kupić? ");
        int quantity = ReadChoice();

        if (quantity <= 0)
        {
            Console.WriteLine("Niepoprawna ilość.");
            return;
        }

        ITurnAction action = new BuyIngredientAction(ingredient, quantity);
        ExecuteActionNow(action);
    }

    private void HandleBrewing()
    {
        Player player = gameEngine.GameState.Player;
        List<Recipe> recipes = player.RecipeBook.GetRecipes();

        if (recipes.Count == 0)
        {
            Console.WriteLine("Nie znasz jeszcze żadnych receptur.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("=== Znane receptury ===");

        for (int i = 0; i < recipes.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {recipes[i]}");
        }

        Console.Write("Wybierz recepturę: ");
        int recipeIndex = ReadChoice() - 1;

        if (recipeIndex < 0 || recipeIndex >= recipes.Count)
        {
            Console.WriteLine("Niepoprawny wybór receptury.");
            return;
        }

        Recipe selectedRecipe = recipes[recipeIndex];

        int requiredCount = selectedRecipe.Requirements.Sum(requirement => requirement.Amount);
        List<Ingredient> selectedIngredients = SelectIngredientsFromInventory(requiredCount);

        if (selectedIngredients.Count != requiredCount)
        {
            Console.WriteLine("Nie wybrano odpowiedniej liczby składników.");
            return;
        }

        BrewingService brewingService = new BrewingService(new ClassicBrewingStrategy());
        int timeCost = ChooseBrewingStrategy(brewingService);

        ITurnAction action = new BrewPotionAction(
            selectedIngredients,
            selectedRecipe,
            brewingService,
            timeCost
        );

        ExecuteActionNow(action);
    }

    private int ChooseBrewingStrategy(BrewingService brewingService)
    {
        Console.WriteLine();
        Console.WriteLine("Wybierz sposób warzenia:");
        Console.WriteLine("1. Klasyczne — stabilna jakość, koszt 2 czasu");
        Console.WriteLine("2. Szybkie — niższa jakość, koszt 1 czasu");
        Console.WriteLine("3. Eksperymentalne — ryzyko, koszt 2 czasu");
        Console.Write("Wybór: ");

        int choice = ReadChoice();

        switch (choice)
        {
            case 2:
                brewingService.SetStrategy(new FastBrewingStrategy());
                return 1;

            case 3:
                brewingService.SetStrategy(new ExperimentalBrewingStrategy());
                return 2;

            case 1:
            default:
                brewingService.SetStrategy(new ClassicBrewingStrategy());
                return 2;
        }
    }

    private void HandleExperiment()
    {
        Console.WriteLine();
        Console.Write("Ile składników chcesz użyć do eksperymentu? ");
        int count = ReadChoice();

        if (count <= 0)
        {
            Console.WriteLine("Niepoprawna liczba składników.");
            return;
        }

        List<Ingredient> selectedIngredients = SelectIngredientsFromInventory(count);

        if (selectedIngredients.Count != count)
        {
            Console.WriteLine("Nie wybrano odpowiedniej liczby składników.");
            return;
        }

        ITurnAction action = new ExperimentAction(selectedIngredients);
        ExecuteActionNow(action);
    }

    private void HandleOrders()
    {
        List<CustomerOrder> orders = gameEngine.GameState.Orders;
        List<Potion> potions = gameEngine.GameState.Player.Inventory.GetPotions();

        if (orders.Count == 0)
        {
            Console.WriteLine("Brak dostępnych zamówień.");
            return;
        }

      

        Console.WriteLine();
        Console.WriteLine("=== Zamówienia ===");

        for (int i = 0; i < orders.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {orders[i]}");
        }

          if (potions.Count == 0)
        {
            Console.WriteLine("Nie masz żadnych mikstur do oddania.");
            return;
        }

        Console.Write("Wybierz zamówienie: ");
        int orderIndex = ReadChoice() - 1;

        if (orderIndex < 0 || orderIndex >= orders.Count)
        {
            Console.WriteLine("Niepoprawny wybór zamówienia.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine("=== Twoje mikstury ===");

        for (int i = 0; i < potions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {potions[i]}");
        }

        Console.Write("Wybierz miksturę: ");
        int potionIndex = ReadChoice() - 1;

        if (potionIndex < 0 || potionIndex >= potions.Count)
        {
            Console.WriteLine("Niepoprawny wybór mikstury.");
            return;
        }

        ITurnAction action = new FulfillOrderAction(
            orders[orderIndex],
            potions[potionIndex]
        );

        ExecuteActionNow(action);
    }

    private List<Ingredient> SelectIngredientsFromInventory(int count)
    {
        List<Ingredient> inventoryIngredients = gameEngine.GameState.Player.Inventory.GetIngredients();
        List<Ingredient> availableIngredients = new(inventoryIngredients);
        List<Ingredient> selectedIngredients = new();

        if (availableIngredients.Count < count)
        {
            Console.WriteLine("Nie masz tylu składników w ekwipunku.");
            return selectedIngredients;
        }

        for (int selected = 0; selected < count; selected++)
        {
            Console.WriteLine();
            Console.WriteLine($"Wybierz składnik {selected + 1}/{count}:");

            for (int i = 0; i < availableIngredients.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableIngredients[i]}");
            }

            Console.Write("Wybór: ");
            int index = ReadChoice() - 1;

            if (index < 0 || index >= availableIngredients.Count)
            {
                Console.WriteLine("Niepoprawny wybór.");
                return new List<Ingredient>();
            }

            selectedIngredients.Add(availableIngredients[index]);
            availableIngredients.RemoveAt(index);
        }

        return selectedIngredients;
    }

    private void ExecuteActionNow(ITurnAction action)
    {
        bool added = gameEngine.AddAction(action);

        if (added)
        {
            gameEngine.ExecuteTurnActions();
        }
    }
}