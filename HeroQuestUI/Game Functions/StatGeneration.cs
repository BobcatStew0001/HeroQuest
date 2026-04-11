namespace HeroQuestUI.Charcter;

public class StatGeneration
{
    public static int GenerateRandomHealth()
    {
        return Random.Shared.Next(75, 100);
    }

    public static int GenerateRandomHeroAttack()
    {
        return Random.Shared.Next(20, 35);
    }

    public static int GenerateRandomEnemyAttack()
    {
        return Random.Shared.Next(5, 16);
    }
}