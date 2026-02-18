namespace p2;

public class Task2
{
    public void Run()
    {
        Console.Write("Enter the number of members: ");
        int n = getInt();
        int[] votes = new int[n];
        
        Console.WriteLine("""
                      [0] No;
                      [1] Yes;
                      [2] Hard to answer;
                      """);
        
        for (int i = 0; i < n; i++)
        {
            int vote;
            bool isValid;

            do
            {
                Console.Write($"Enter vote {i + 1}: ");
                vote = getInt();
        
                isValid = vote >= 0 && vote <= 3;

                if (!isValid)
                {
                    Console.WriteLine("Invalid vote. Please enter a value between 0 and 3.");
                }

            } while (!isValid);

            votes[i] = vote;
        }
        printResults(votes);
    }

    private void printResults(int[] votes)
    {
        int positive = votes.Count(x => x == 1);
        int negative = votes.Count(x => x == 0);
        int hardToAnswer = votes.Count(x => x == 2);
        
        int total = votes.Length;

        int positivePercentage = (int)Math.Round((double)positive / total * 100);
        int negativePercentage = (int)Math.Round((double)negative / total * 100);
        int hardToAnswerPercentage = (int)Math.Round((double)hardToAnswer / total * 100);

        bool isWinner = positive >= negative;
        Console.WriteLine($"""
                           Yes - {positive} ({positivePercentage}%)
                           No - {negative} ({negativePercentage}%)
                           Hard to answer - {hardToAnswer} ({hardToAnswerPercentage}%);
                           Winner: {isWinner}
                           """);
        
    }
    
    private int getInt()
    {
        int result = 0;
        try
        {
            result = int.Parse(Console.ReadLine().Trim());
        }
        catch (FormatException)
        {
            Console.WriteLine("Потрібно ввести число!");
            Environment.Exit(1);
        }

        return result;
    }
}