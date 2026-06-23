namespace AlchemistWorkshop.Models;
using AlchemistWorkshop.Shop;

/*used in: Shop, Equipment,  Startegy,*/
public class Ingredient:IPurchasable
{
    public string Name { get; }
    public IngredientType Type { get; }
    public int Price { get; }

    public Ingredient(string name, IngredientType type,  int price)
    {
        Name = name;
        Type = type;
        Price = price;
    }

    public int GetPrice()
    {
        return Price;
    }
     public override string ToString()
    {
        return $"{Name} | typ: {Type}  | cena: {Price}";
    }
}

/*uzywany w: Inventory, Shop, Recipe.Matches() - Recipe, 
*IBrewingStrategy / strategie warzenia — przekazywany jako lista składników do warzenia.
*BrewPotionAction — składniki wybrane do znanej receptury.
*ExperimentAction — składniki wybrane do eksperymentu.
*ConsoleUI — wyświetlanie i wybieranie składników.
*Program.cs — tworzenie składników w sklepie.*/