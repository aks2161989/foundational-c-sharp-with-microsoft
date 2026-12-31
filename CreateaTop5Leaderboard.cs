using System;

public class TopFiveLeaderboard
{

    public TopFiveLeaderboard()
	{
	}

	public static void Main(String[] args)
	{
        // Set up the game
        Random random = new Random();
        int roundsPlayed = 3;
        List<int> allScores = new List<int>();

        Console.WriteLine($"Playing {roundsPlayed} rounds \n");

        // Simulate playing rounds and log every score
        for (int round = 1; round <= roundsPlayed; round++)
                {
            int score = random.Next(0, 101);
            allScores.Add(score);
            Console.WriteLine($"Round {round}: Score {score} points");
                }

        Console.WriteLine($"Total rounds logged: {allScores.Count}");

        // Build the Top 5 leaderboard array
        allScores.Sort();
        allScores.Reverse();
        int[] leaderooard = new int[5];

        int itemsToCopy = Math.Min(allScores.Count, leaderooard.Length);

        for (int i = 0; i < itemsToCopy; i++)
                {
            leaderooard[i] = allScores[i];
                }

        // Print the leaderboard
        Console.WriteLine($"{"Players", -15}: {"Scores", 6}");
        for (int i = 0; i < leaderooard.Length; i++)
        {
            if(i < itemsToCopy)
            {
                Console.WriteLine($"{i + 1, -15} {leaderooard[i], 6}");
            }
            else
            {
                Console.WriteLine($"{i + 1, -15} {leaderooard[i], 6}");
            }
        }
    }
}
