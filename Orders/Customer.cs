namespace AlchemistWorkshop.Orders;

public class Customer
{
    public string Name { get; }
    public string PreferredEffect { get; }

    public Customer(string name, string preferredEffect)
    {
        Name = name;
        PreferredEffect = preferredEffect;
    }

    public override string ToString()
    {
        return $"{Name} | preferowany efekt: {PreferredEffect}";
    }
}