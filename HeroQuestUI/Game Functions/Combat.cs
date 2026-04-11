namespace HeroQuestUI.Charcter;

public static class Combat
{
    public static void HeroVsSingleEnemy(Hero hero, Enemy enemy)
    {
        while (hero.Health > 0 && enemy.Health > 0)
        {
            UserInteraction.GameDialogue(
                $"\n{hero.Name} has ({hero.Health} health remaining. and has {hero.AttackDamage} attack damage.) vs {enemy.Name} has ({enemy.Health} health remaining, and has {enemy.AttackDamage}");
            Thread.Sleep(2000);

            UserInteraction.GameDialogue($"{hero.Name} attacks {enemy.Name}"); 
            enemy.TakeDamage(hero.Attack());
                UserInteraction.GameDialogue($"{enemy.Name} has {enemy.Health} health remaining.");
                Thread.Sleep(2000);

                if (enemy.Health <= 0)
                {
                    UserInteraction.GameDialogue($"{enemy.Name} has been defeated!");
                    Thread.Sleep(2000);
                    break; 
                }

                UserInteraction.GameDialogue($"\n{hero.Name} has ({hero.Health} health remaining. and has {hero.AttackDamage} attack damage.) vs {enemy.Name} has ({enemy.Health} health remaining, and has {enemy.AttackDamage}");
                hero.TakeDamage(enemy.Attack());
                UserInteraction.GameDialogue($"{hero.Name} has {hero.Health} health remaining.");
                Thread.Sleep(2000);

                if (hero.Health <= 0)
                {
                    UserInteraction.GameDialogue($"{hero.Name} has been defeated!");
                    Thread.Sleep(2000);
                    break; 
                }
        }
    }    
}