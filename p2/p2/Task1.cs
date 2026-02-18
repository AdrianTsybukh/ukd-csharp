namespace p2;

public class Task1
{
    public void Run()
    {
        int n = getInt();
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            arr[i] = getInt();
        }

        Console.WriteLine(string.Join(", ", arr));
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write($"{arr[i]}\t");
        }

        Console.WriteLine();
        Console.WriteLine($"""
                           Sum: {arr.Sum()};
                           Average: {arr.Average()};
                           Min: {arr.Min()};
                           Max: {arr.Max()};
                           """);
    }

    private int sum(int[] arr)
    {
        int sum = 0;
        foreach (int num in arr)
        {
            sum += num;
        }

        return sum;
    }
 
    private int min(int[] arr)
    {
        int min = arr[0];
        foreach (int num in arr)
        {
            min = Math.Min(min, num);
        }

        return min;
    }

    private int max(int[] arr)
    {
        int max = arr[0];
        foreach (int num in arr)
        {
            max = Math.Max(max, num);
        }

        return max;
    }

    private int avg(int[] arr)
    {
        int total = sum(arr);
        return total / arr.Length;
    }

    private int getInt()
    {
        int result = 0;
        try
        {
            result = Int32.Parse(Console.ReadLine().Trim());
        }
        catch (FormatException)
        {
            Console.WriteLine("Потрібно ввести число!");
            Environment.Exit(1);
        }

        return result;
    }
}