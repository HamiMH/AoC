using System.Diagnostics;

namespace Day10cs;

internal class Program
{
    static void Main(string[] args)
    {
        List<string> inputCol = new List<string>();
        string inp = Console.ReadLine();
        //while ((lineIn1 = Console.ReadLine()) != null)
        using (StreamReader file = new StreamReader("..\\..\\..\\" + inp + ".txt"))
        {
            string? ln;

            while ((ln = file.ReadLine()) != null)
            {
                inputCol.Add(ln);
            }
        }
        Stopwatch sw = new Stopwatch();
        sw.Start();
        string result1 = GetResult1(inputCol);
        sw.Stop();
        Console.WriteLine("Result 1:"); ;
        Console.WriteLine(result1);
        Console.WriteLine("Time was: " + sw.ElapsedMilliseconds + " ms.");

        Console.WriteLine("");
        Console.WriteLine("");

        sw.Reset();
        sw.Start();
        string result2 = GetResult2(inputCol);
        sw.Stop();
        Console.WriteLine("Result 2:"); ;
        Console.WriteLine(result2);
        Console.WriteLine("Time was: " + sw.ElapsedMilliseconds + " ms.");
    }


    private static string GetResult1(List<string> inputCol)
    {
        long retVal = +1;
        List<string> grid = new();
        foreach (string line in inputCol)
        {
            if (line.Length == 0)
            {
                retVal *= ReolveMaze(grid);
                grid = new();
                continue;
            }
            grid.Add(line);
        }
        retVal *= ReolveMaze(grid);

        return retVal.ToString();
    }

    private static long ReolveMaze(List<string> grid)
    {
        List<(int, int)> starts = new();
        List<(int, int)> ends = new();
        for (int y = 0; y < grid.Count; y++)
            for (int x = 0; x < grid[0].Length; x++)
            {
                if (grid[y][x] == 'S')
                    starts.Add((x, y));
                else if (grid[y][x] == '@')
                    ends.Add((x, y));
            }

        int[,] map = new int[grid[0].Length, grid.Count];
        for (int y = 0; y < grid.Count; y++)
            for (int x = 0; x < grid[0].Length; x++)
                map[x, y] = -1;

        foreach ((int, int) xx in starts)
        {
            FloodFill(xx, grid, map);
        }
        long retVal = 0;
        foreach ((int x, int y) in ends)
        {
            retVal += map[x, y];
        }

        return retVal;
    }

    private static void FloodFill((int, int) xx, List<string> grid, int[,] map)
    {
        Queue<(int, int, int)> que = new();
        que.Enqueue((xx.Item1, xx.Item2, 0));
        while (que.Count > 0)
        {
            (int x, int y, int cost) = que.Dequeue();
            if (grid[y][x] == '#')
                continue;
            if (map[x, y] == -1)
            {
                map[x, y] = cost;
                que.Enqueue((x + 1, y, cost + 1));
                que.Enqueue((x - 1, y, cost + 1));
                que.Enqueue((x, y + 1, cost + 1));
                que.Enqueue((x, y - 1, cost + 1));
            }
        }
    }

    private static string GetResult2(List<string> inputCol)
    {
        long retVal = +1;
        List<string> grid = new();
        foreach (string line in inputCol)
        {
            if (line.Length == 0)
            {
                retVal *= ResolveMazeInSync(grid);
                grid = new();
                continue;
            }
            grid.Add(line);
        }
        retVal *= ResolveMazeInSync(grid);

        return retVal.ToString();
    }

    private static long ResolveMazeInSync(List<string> grid)
    {
        List<(int, int)> starts = new();
        List<(int, int)> ends = new();
        for (int y = 0; y < grid.Count; y++)
            for (int x = 0; x < grid[0].Length; x++)
            {
                if (grid[y][x] == '@')
                    starts.Add((x, y));
                else if (grid[y][x] == 'S')
                    ends.Add((x, y));
            }
        //ends.Sort();

        StateMachine smStart = new StateMachine(starts);

        Queue<(StateMachine, int)> que = new();
        que.Enqueue((smStart, 0));

        Dictionary<StateMachine, int> MEMO = new();
        while (que.Count > 0)
        {
            (StateMachine sm, int cost) = que.Dequeue();
            if (MEMO.ContainsKey(sm))
                continue;
            MEMO[sm] = cost;
            if (sm.IsAllInEnd(ends))
            {
                Console.WriteLine(cost);
                return cost;
            }

            for (int i = 0; i < 4; i++)
            {
                StateMachine newSm = sm.Go(i, grid);
                que.Enqueue((newSm, cost + 1));
            }
        }
        throw new NotImplementedException();
    }
}


public class StateMachine : IEquatable<StateMachine>
{
    public bool Equals(StateMachine? other) =>
    other is not null && AllStates.SequenceEqual(other.AllStates);

    public override bool Equals(object? obj) =>
        obj is StateMachine other && Equals(other);

    public override int GetHashCode()
    {
        var hash = new HashCode();
        foreach (var state in AllStates)
            hash.Add(state);

        return hash.ToHashCode();
    }
    public static (int, int)[] Directions = { (1, 0), (0, 1), (-1, 0), (0, -1) };
    public (int, int)[] AllStates;

    public StateMachine(List<(int, int)> starts)
    {
        AllStates = new (int, int)[starts.Count];
        int index = 0;
        foreach ((int x, int y) in starts)
        {
            AllStates[index] = (x, y);
            index++;
        }
    }
    public StateMachine Go(int direction, List<string> grid)
    {
        List<(int, int)> starts = new();
        (int dx, int dy) = Directions[direction];
        foreach ((int x, int y) in AllStates)
        {
            if (grid[y + dy][x + dx] == '#')
                starts.Add((x, y));
            else
                starts.Add((x + dx, y + dy));
        }
        return new StateMachine(starts);
    }

    internal bool IsAllInEnd(List<(int, int)> ends)
    {
        for (int i = 0; i < AllStates.Count(); i++)
            if (ends[i] != AllStates[i])
                return false;
        return true;
    }

    //internal bool IsAllInEnd(List<(int, int)> ends)
    //{
    //    List<(int, int)> sortedCurr = new();
    //    foreach ((int, int) xx in AllStates)
    //        sortedCurr.Add(xx);
    //    sortedCurr.Sort();

    //    for (int i = 0; i < sortedCurr.Count; i++)
    //        if (ends[i] != sortedCurr[i])
    //            return false;
    //    return true;
    //}
}