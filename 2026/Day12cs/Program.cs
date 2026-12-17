using System.Diagnostics;

namespace Day12cs;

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
        Dictionary<char, Room> rooms = new Dictionary<char, Room>();
        int index = 0;
        char roomName = '.';
        List<string> recursiveLayout = new();
        List<string> mundaneLayout = new();
        for (; index < inputCol.Count;)
        {
            string nameLine = inputCol[index];
            int ind = nameLine.IndexOf('"');
            roomName = nameLine[ind + 1];
            index++;
            index++;
            recursiveLayout = new();
            mundaneLayout = new();
            for (; index < inputCol.Count; index++)
            {
                if (inputCol[index].Count() == 0)
                    break;
                recursiveLayout.Add(inputCol[index]);
            }
            index++;
            for (; index < inputCol.Count; index++)
            {
                if (inputCol[index].Count() == 0)
                    break;
                mundaneLayout.Add(inputCol[index]);
            }
            index++;
            index++;
            rooms[roomName] = new Room(roomName, recursiveLayout, mundaneLayout);
        }
        rooms[roomName] = new Room(roomName, recursiveLayout, mundaneLayout);

        Grid grid = new Grid(rooms, 9);

        //for(int j=0;j<grid.SizeTotal;j++)
        //{
        //    for (int i = 0; i < grid.SizeTotal; i++)
        //    {
        //        Console.Write(grid.GetAt(i, j));
        //    }
        //    Console.WriteLine();
        //}
        //    Console.WriteLine();

        return ResolveCost(grid).ToString();
    }

    private static int ResolveCost(Grid grid)
    {
        Dictionary<(int, int), int> dist = new();
        PriorityQueue<(int, int, int), int> prQu = new();
        for (int i = 0; i < grid.SizeTotal; i++)
            if (grid.GetAt(0, i) == '.')
            {
                prQu.Enqueue((0, i, 0), 0);
            }

        while (prQu.Count > 0)
        {
            (int x, int y, int cost) = prQu.Dequeue();
            if (grid.GetAt(x, y) == '#')
                continue;
            if (dist.ContainsKey((x, y)) && dist[(x, y)] <= cost)
                continue;

            if (x == grid.SizeTotal - 1)
                return cost;
            dist[(x, y)] = cost;
            if (x > 0 )
                prQu.Enqueue((x - 1, y, cost + 1), cost + 1 - (x - 1));
            if (y > 0 )
                prQu.Enqueue((x, y - 1, cost + 1), cost + 1 - x);

            if (x < grid.SizeTotal - 1 )
                prQu.Enqueue((x + 1, y, cost + 1), cost + 1 - (x + 1));
            if (y < grid.SizeTotal - 1 )
                prQu.Enqueue((x, y + 1, cost + 1), cost + 1 - x);

            //if (x > 0 && grid.GetAt(x - 1, y) == '.')
            //    prQu.Enqueue((x - 1, y, cost + 1), cost + 1 - (x - 1));
            //if (y > 0 && grid.GetAt(x, y - 1) == '.')
            //    prQu.Enqueue((x, y - 1, cost + 1), cost + 1 - x);

            //if (x < grid.SizeTotal - 1 && grid.GetAt(x + 1, y) == '.')
            //    prQu.Enqueue((x + 1, y, cost + 1), cost + 1 - (x + 1));
            //if (y < grid.SizeTotal - 1 && grid.GetAt(x, y + 1) == '.')
            //    prQu.Enqueue((x, y + 1, cost + 1), cost + 1 - x);
        }
        return -1;
    }

    private static string GetResult2(List<string> inputCol)
    {
        return "";
    }
}
