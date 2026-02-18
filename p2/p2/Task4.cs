namespace p2;

public class Task4
{
    public void Run()
    {
        int[,] room = randomMatrix(4, 5);
        printMatrix(room);
        Console.WriteLine($"Taken: {getTakenSeatsCount(room)}");
        Console.WriteLine($"Free: {getFreeSeatsCount(room)}");

        Console.WriteLine($"Row {getMostCrowdedRow(room)} is the most crowded.");
    }
    
    private int[,] randomMatrix(int rows, int cols)
    {
        int[,] result = new int[rows, cols];
        Random rand = new Random();
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                result[i, j] = rand.Next(0, 2);
            }
        }

        return result;
    }

    private void printMatrix(int[,] matrix)
    {
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                Console.Write($"{matrix[i, j]} ");
            }

            Console.WriteLine();
        }
    }

    private int getTakenSeatsCount(int[,] matrix)
    {
        int count = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] == 1)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private int getFreeSeatsCount(int[,] matrix)
    {
        int count = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] == 0)
                {
                    count++;
                }
            }
        }

        return count;
    }

    private int getMostCrowdedRow(int[,] matrix)
    {
        int[] takenSeats = new int[matrix.GetLength(1)];
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            int takenRow = 0;
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                if (matrix[i, j] == 1)
                {
                    takenRow++;
                    takenSeats[i] = takenRow;
                }
            }
        }

        return Array.IndexOf(takenSeats, takenSeats.Max());
    }
}