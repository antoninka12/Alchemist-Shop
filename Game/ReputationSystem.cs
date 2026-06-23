namespace AlchemistWorkshop.Game;

public class ReputationSystem
{
    public int Reputation { get; private set; }

    public ReputationSystem(int startingReputation = 0)
    {
        Reputation = startingReputation;
    }

    public void AddReputation(int amount)
    {
        Reputation += amount;

        if (Reputation < 0)
        {
            Reputation = 0;
        }
    }

    public string GetLevel()
    {
        if (Reputation >= 60)
        {
            return "Mistrz alchemii";
        }

        if (Reputation >= 30)
        {
            return "Znany alchemik";
        }

        if (Reputation >= 10)
        {
            return "Początkujący alchemik";
        }

        return "Nieznany warsztat";
    }

    public override string ToString()
    {
        return $"{Reputation} ({GetLevel()})";
    }
}