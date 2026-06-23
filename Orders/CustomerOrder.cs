using AlchemistWorkshop.Game;
using AlchemistWorkshop.Models;

namespace AlchemistWorkshop.Orders;

public class CustomerOrder
{
    public Customer Customer { get; }
    public string RequiredPotionEffect { get; }
    public int MinQuality { get; }
    public int RewardGold { get; }
    public int ReputationReward { get; }

    public CustomerOrder(
        Customer customer,
        string requiredPotionEffect,
        int minQuality,
        int rewardGold,
        int reputationReward)
    {
        Customer = customer;
        RequiredPotionEffect = requiredPotionEffect;
        MinQuality = minQuality;
        RewardGold = rewardGold;
        ReputationReward = reputationReward;
    }

    public bool CanFulfill(Potion potion)
    {
        return potion.Effect == RequiredPotionEffect
               && potion.Quality >= MinQuality;
    }

    public bool Fulfill(Player player, Potion potion)
    {
        if (!CanFulfill(potion))
        {
            Console.WriteLine("Ta mikstura nie spełnia wymagań zamówienia.");
            return false;
        }

        player.AddGold(RewardGold);
        player.ReputationSystem.AddReputation(ReputationReward);
        player.Inventory.RemovePotion(potion);

        Console.WriteLine($"Zamówienie wykonane! Otrzymano {RewardGold} złota i {ReputationReward} reputacji.");
        return true;
    }

    public override string ToString()
    {
        return $"{Customer.Name} chce miksturę o efekcie {RequiredPotionEffect}, " +
               $"jakość min. {MinQuality} | nagroda: {RewardGold} złota, +{ReputationReward} reputacji";
    }
}