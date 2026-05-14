using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\nChoose Option");
            Console.WriteLine("1. ASCII Code To String");
            Console.WriteLine("2. GCD Sum");
            Console.WriteLine("3. Connected Clusters");
            Console.WriteLine("4. String Transformation");
            Console.WriteLine("5. Exit");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ConvertAsciiToString();
                    break;

                case "2":
                    CalculateGcdSum();
                    break;

                case "3":
                    FindConnectedClusters();
                    break;

                case "4":
                    FindTransformation();
                    break;

                case "5":
                    return;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }
        }
    }

    static void ConvertAsciiToString()
    {
        Console.WriteLine("Enter ASCII values separated by -");
        string input = Console.ReadLine();

        try
        {
            string result = string.Concat(
                input.Split('-')
                     .Select(x => (char)int.Parse(x))
            );

            Console.WriteLine("Result: " + result);
        }
        catch
        {
            Console.WriteLine("Invalid Input");
        }
    }

    static void CalculateGcdSum()
    {
        Console.WriteLine("How many lines do you want to enter?");
        int n = int.Parse(Console.ReadLine());

        int totalGcdSum = 0;

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine("Enter line:");
            string line = Console.ReadLine();

            bool isValid = Regex.IsMatch(
                line,
                @"^\s*-?\d+\s*(,?\s*-?\d+\s*){2}$"
            );

            if (!isValid)
            {
                continue;
            }

            string[] parts = Regex.Split(line.Trim(), @"[\s,]+");

            if (parts.Length != 3)
            {
                continue;
            }

            int num1 = int.Parse(parts[0]);
            int num2 = int.Parse(parts[1]);
            int num3 = int.Parse(parts[2]);

            int gcd = GCD(GCD(num1, num2), num3);

            totalGcdSum += gcd;
        }

        Console.WriteLine("Total GCD Sum: " + totalGcdSum);
    }

    static int GCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);

        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }

        return a;
    }

    static void FindConnectedClusters()
    {
        Console.WriteLine("Enter number of rows:");
        int rows = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter number of columns:");
        int cols = int.Parse(Console.ReadLine());

        int[,] grid = new int[rows, cols];
        bool[,] visited = new bool[rows, cols];

        Console.WriteLine("Enter grid values row by row:");

        for (int i = 0; i < rows; i++)
        {
            string[] rowValues = Console.ReadLine().Split(' ');

            for (int j = 0; j < cols; j++)
            {
                grid[i, j] = int.Parse(rowValues[j]);
            }
        }

        int clusterCount = 0;

        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                if (grid[i, j] == 1 && !visited[i, j])
                {
                    DFS(grid, visited, i, j, rows, cols);
                    clusterCount++;
                }
            }
        }

        Console.WriteLine("Clusters: " + clusterCount);
    }

    static void DFS(int[,] grid, bool[,] visited, int row, int col, int rows, int cols)
    {
        if (row < 0 || col < 0 || row >= rows || col >= cols)
        {
            return;
        }

        if (visited[row, col] || grid[row, col] == 0)
        {
            return;
        }

        visited[row, col] = true;

        DFS(grid, visited, row - 1, col, rows, cols);
        DFS(grid, visited, row + 1, col, rows, cols);
        DFS(grid, visited, row, col - 1, rows, cols);
        DFS(grid, visited, row, col + 1, rows, cols);
    }

    static void FindTransformation()
    {
        Console.WriteLine("Enter Start String:");
        string start = Console.ReadLine();

        Console.WriteLine("Enter End String:");
        string end = Console.ReadLine();

        var result = FindShortestTransformation(start, end);

        Console.WriteLine("Minimum Steps: " + result.minSteps);
        Console.WriteLine("Shortest Paths: " + result.pathCount);
    }

    static (int minSteps, int pathCount) FindShortestTransformation(string start, string end)
    {
        HashSet<char> chars = new HashSet<char>();

        foreach (char c in start)
        {
            chars.Add(c);
        }

        foreach (char c in end)
        {
            chars.Add(c);
        }

        char[] allowedChars = chars.ToArray();

        Queue<string> queue = new Queue<string>();

        Dictionary<string, int> distance = new Dictionary<string, int>();

        Dictionary<string, int> ways = new Dictionary<string, int>();

        queue.Enqueue(start);

        distance[start] = 0;
        ways[start] = 1;

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();

            int currentDistance = distance[current];

            for (int i = 0; i < current.Length; i++)
            {
                foreach (char ch in allowedChars)
                {
                    if (current[i] == ch)
                    {
                        continue;
                    }

                    char[] temp = current.ToCharArray();
                    temp[i] = ch;

                    string next = new string(temp);

                    if (next.Contains("CC"))
                    {
                        continue;
                    }

                    if (!distance.ContainsKey(next))
                    {
                        distance[next] = currentDistance + 1;
                        ways[next] = ways[current];

                        queue.Enqueue(next);
                    }
                    else if (distance[next] == currentDistance + 1)
                    {
                        ways[next] += ways[current];
                    }
                }
            }
        }

        if (distance.ContainsKey(end))
        {
            return (distance[end], ways[end]);
        }

        return (-1, 0);
    }
}