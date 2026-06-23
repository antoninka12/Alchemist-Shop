namespace AlchemistWorkshop.Models;

public class Potion
{
    public string Name { get; }
    public string Effect { get; }
    public int Quality { get; }
    public int Value { get; }

    public Potion(string name, string effect, int quality, int value)
    {
        Name = name;
        Effect = effect;
        Quality = quality;
        Value = value;
    }

    public override string ToString()
    {
        return $"{Name} | efekt: {Effect} | jakość: {Quality} | wartość: {Value}";
    }
}
/*uzywane w:
*Inventory
*Recipe.CreatePotion() — receptura tworzy miksturę
*IBrewingStrategy / strategie (Brew) — strategie zwracają Potion przez Recipe
*BrewingService BrewingService uruchamia proces warzenia - BrewPotion :  return Strategy.Brew , 
* a konkretna strategia (Classic, Fast, Experimental) decyduje, jakiej jakości będzie mikstura. Receptura decyduje, jaka mikstura powstaje.
*BrewPotionAction — dodaje uwarzoną miksturę do ekwipunku, korzysta z brewing service
*ExperimentAction — dodaje miksturę z eksperymentu albo tworzy nieudaną, korzysta z brewing service
*CustomerOrder — sprawdza, czy mikstura spełnia zamówienie.
*FulfillOrderAction — przekazuje wybraną miksturę do zamówienia.
*ConsoleUI — wyświetlanie i wybór mikstur.*/