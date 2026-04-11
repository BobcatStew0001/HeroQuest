namespace HeroQuestUI.Charcter;

public static class Game
{
    public static void RunGame()
    {
        UserInteraction.GameDialogue("Welcome to Hero Quest!\n Let's start off by getting the Hero's name");
        var hero = new Hero();
        hero.Name = UserInteraction.GetUserInput("What is your hero's name?");
        hero.Health = StatGeneration.GenerateRandomHealth();
        hero.AttackDamage = StatGeneration.GenerateRandomHeroAttack();
        
        UserInteraction.GameDialogue($"Hello {hero.Name}! Welcome to the Quest");
        UserInteraction.GameDialogue("Would you like to ask me a question?");
        UserInteraction.PlayerInquiry(new string[] { "Who are you", "What is this place", "Goodbye" }, new string[]
            { "I am Captain of the Guard", "This is the peaceful village of Trickhambridge" });
        Thread.Sleep(2000);
        
        UserInteraction.GameDialogue("I sense a threat nearby..");

        var theDarkOne = new Enemy();
        theDarkOne.Name = "The Dark One";
        theDarkOne.Health = StatGeneration.GenerateRandomHealth();
        theDarkOne.AttackDamage = StatGeneration.GenerateRandomEnemyAttack(); 
        
        Combat.HeroVsSingleEnemy(hero, theDarkOne);
        
        UserInteraction.GameDialogue("The End");

    }
}