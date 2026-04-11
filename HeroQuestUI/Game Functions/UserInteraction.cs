namespace HeroQuestUI.Charcter;

public static class UserInteraction
{
    public static void GameDialogue(string text)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(text);
    }

    public static string GetUserInput(string prompt)
    {
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine(prompt);
        return Console.ReadLine();
        
    }

    public static void PlayerDeath(string message)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine(message);
        Thread.Sleep(5000);
        Environment.Exit(0);
    }

    public static void PlayerInquiry(string[] questions, string[] answers)
    {
        bool validChoice = false; 
        var playerChoice = string.Empty;

        while (!validChoice)
        {
            var questionPrompt = "";
            for (int i = 0; i < questions.Length; i++)
            {
                questionPrompt += $"{i + 1}. {questions[i]}\n ";
            }
            playerChoice = GetUserInput(questionPrompt);
            int choiceIndex; 
            while(!int.TryParse(playerChoice, out choiceIndex))
            {
                GameDialogue("I don't understand that answer. Please enter another answer"); 
                GetUserInput(questionPrompt);
            }

            if (choiceIndex == questions.Length)
            {
                GameDialogue("Goodbye Brave Hero!\n");
                return;
            }
            else if (choiceIndex >= 1 && choiceIndex <= questions.Length)
            {
                GameDialogue(questions[choiceIndex - 1]);
            }
            else
            {
                GameDialogue("You choose poorly");
            }
        }
    }
}