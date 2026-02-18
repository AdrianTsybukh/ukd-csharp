namespace p2;

public class Task3
{

    public void Run()
    {
        int[] arr = randomArray(10);
        printArray(arr, false);
        printArray(arr, true);
        int greater = countGreater(arr);
        bool hasDuplicates = hasNeighborDuplicates(arr);
        int indexOfZero = Array.IndexOf(arr, 0);
        Console.WriteLine(hasDuplicates ? "Yes" : "No");
        Console.WriteLine($"Greater count: {greater}");
        Console.WriteLine($"Index of zero: {indexOfZero}");
    }

    private int[] randomArray(int size)
    {
        int[] result = new int[size];
        Random rand = new Random();
        for (int i = 0; i < size; i++)
        {
            result[i] = rand.Next(-1, 100);
        }

        return result;
    }

    private void printArray(int[] arr, bool reversed)
    {
        if (reversed)
        {
            for (int i = arr.Length - 1; i >= 0; i--)
            {
                Console.Write($"{arr[i]} ");
            }

            Console.WriteLine();
        }
        else
        {
            for (int i = 0; i < arr.Length; i++)
            {
                Console.Write($"{arr[i]} ");
            }
            
            Console.WriteLine();
        }
    }

    private int countGreater(int[] arr)
    {
        int count = 0;
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > arr[i - 1])
            {
                count++;
            }
        }
        return count;
    }

    private bool hasNeighborDuplicates(int[] arr)
    {
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] == arr[i - 1])
            {
                return true;
            }
        }

        return false;
    }
}
