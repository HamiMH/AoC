using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Day06cs;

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

    private static List<(long, long)> Dirs = new List<(long, long)>()
    {
        (1,0),
        (0,1),
        (-1,0),
        (0,-1)
    };
    private static string GetResult1(List<string> inputCol)
    {
        Dictionary<long, Node> nodes = new Dictionary<long, Node>();
        foreach (string line in inputCol)
        {
            string[] parts = line.Split('-');
            string node1 = parts[0];
            string[] nodes2 = parts[1].Split(',');
            foreach (string node2 in nodes2)
            {
                long n1 = long.Parse(node1);
                long n2 = long.Parse(node2);
                if (!nodes.ContainsKey(n1))
                    nodes[n1] = new Node(n1);
                if (!nodes.ContainsKey(n2))
                    nodes[n2] = new Node(n2);
                nodes[n1].Adj.Add(n2);
                nodes[n2].Adj.Add(n1);
            }

        }
        long n = (long)Math.Sqrt(nodes.Count);
        long[,] grid = new long[n, n];
        for (long i = 0; i < n; i++)
            for (long j = 0; j < n; j++)
                grid[i, j] = -1;

        long index = -1;
        foreach (var kvp in nodes)
            if (kvp.Value.Adj.Count == 2)
            {
                index = kvp.Key;
                break;
            }

        (long, long) pos = (0, 0);
        int dire = 0;
        int direSide = 1;
        while (true)
        {
            List<long> adj = nodes[index].Adj;
            if (adj.Count == 0)
            {
                break;
            }
            if (adj.Count > 2)
            {
                throw new Exception("More than 2 adjacents");
            }
            if (adj.Count == 1)
            {
                dire = (dire + 1) % 4;
                direSide = (direSide + 1) % 4;

                long nextIndex = adj[0];
                nodes[index].Adj.Remove(nextIndex);
                nodes[nextIndex].Adj.Remove(index);

                grid[pos.Item1, pos.Item2] = index;
                grid[pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2] = nextIndex;
                index = nextIndex;
                pos = (pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2);
            }
            if (adj.Count == 2)
            {
                Node n0 = nodes[adj[0]];
                Node n1 = nodes[adj[1]];
                Node next;
                Node side;
                (long, long) nextPos = (pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2);
                (long, long) sidePos = (pos.Item1 + Dirs[direSide].Item1, pos.Item2 + Dirs[direSide].Item2);
                if (n0.Adj.Count < n1.Adj.Count)
                {
                    next = n0;
                    side = n1;
                }
                else if (n0.Adj.Count > n1.Adj.Count)
                {
                    next = n1;
                    side = n0;
                }
                else if (n0.Position == (-1, -1))
                {
                    next = n0;
                    side = n1;
                }
                else if (n0.Position == (-1, -1))
                {
                    next = n1;
                    side = n0;
                }
                else if (n0.Position == sidePos)
                {
                    next = n1;
                    side = n0;
                }
                else if (n1.Position == sidePos)
                {
                    next = n0;
                    side = n1;
                }
                else
                {
                    throw new Exception("Cannot determine next and side nodes");
                }
                grid[pos.Item1, pos.Item2] = index;
                grid[nextPos.Item1, nextPos.Item2] = next.Index;
                grid[sidePos.Item1, sidePos.Item2] = side.Index;
                nodes[index].Position = pos;
                next.Position = nextPos;
                side.Position = sidePos;
                nodes[index].Adj.Remove(next.Index);
                nodes[index].Adj.Remove(side.Index);
                next.Adj.Remove(index);
                side.Adj.Remove(index);

                index = next.Index;
                pos = nextPos;
            }
        }

        return grid[n/2, n/2].ToString();
    }

    private static string GetResult2(List<string> inputCol)
    {
        Dictionary<long, Node> nodes = new Dictionary<long, Node>();
        foreach (string line in inputCol)
        {
            string[] parts = line.Split('-');
            string node1 = parts[0];
            string[] nodes2 = parts[1].Split(',');
            foreach (string node2 in nodes2)
            {
                long n1 = long.Parse(node1);
                long n2 = long.Parse(node2);
                if (!nodes.ContainsKey(n1))
                    nodes[n1] = new Node(n1);
                if (!nodes.ContainsKey(n2))
                    nodes[n2] = new Node(n2);
                nodes[n1].Adj.Add(n2);
                nodes[n2].Adj.Add(n1);
            }

        }
        long n = (long)Math.Sqrt(nodes.Count);
        long[,] grid = new long[n, n];
        for (long i = 0; i < n; i++)
            for (long j = 0; j < n; j++)
                grid[i, j] = -1;

        long index = -1;
        foreach (var kvp in nodes)
            if (kvp.Value.Adj.Count == 2)
            {
                index = kvp.Key;
                break;
            }

        (long, long) pos = (0, 0);
        int dire = 0;
        int direSide = 1;
        while (true)
        {
            List<long> adj = nodes[index].Adj;
            if (adj.Count == 0)
            {
                break;
            }
            if (adj.Count > 2)
            {
                throw new Exception("More than 2 adjacents");
            }
            if (adj.Count == 1)
            {
                dire = (dire + 1) % 4;
                direSide = (direSide + 1) % 4;

                long nextIndex = adj[0];
                nodes[index].Adj.Remove(nextIndex);
                nodes[nextIndex].Adj.Remove(index);

                grid[pos.Item1, pos.Item2] = index;
                grid[pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2] = nextIndex;
                index = nextIndex;
                pos = (pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2);
            }
            if (adj.Count == 2)
            {
                Node n0 = nodes[adj[0]];
                Node n1 = nodes[adj[1]];
                Node next;
                Node side;
                (long, long) nextPos = (pos.Item1 + Dirs[dire].Item1, pos.Item2 + Dirs[dire].Item2);
                (long, long) sidePos = (pos.Item1 + Dirs[direSide].Item1, pos.Item2 + Dirs[direSide].Item2);
                if (n0.Adj.Count < n1.Adj.Count)
                {
                    next = n0;
                    side = n1;
                }
                else if (n0.Adj.Count > n1.Adj.Count)
                {
                    next = n1;
                    side = n0;
                }
                else if (n0.Position == (-1, -1))
                {
                    next = n0;
                    side = n1;
                }
                else if (n0.Position == (-1, -1))
                {
                    next = n1;
                    side = n0;
                }
                else if (n0.Position == sidePos)
                {
                    next = n1;
                    side = n0;
                }
                else if (n1.Position == sidePos)
                {
                    next = n0;
                    side = n1;
                }
                else
                {
                    throw new Exception("Cannot determine next and side nodes");
                }
                grid[pos.Item1, pos.Item2] = index;
                grid[nextPos.Item1, nextPos.Item2] = next.Index;
                grid[sidePos.Item1, sidePos.Item2] = side.Index;
                nodes[index].Position = pos;
                next.Position = nextPos;
                side.Position = sidePos;
                nodes[index].Adj.Remove(next.Index);
                nodes[index].Adj.Remove(side.Index);
                next.Adj.Remove(index);
                side.Adj.Remove(index);

                index = next.Index;
                pos = nextPos;
            }
        }

        Console.WriteLine(nodes[1].Position);
        Console.WriteLine(nodes[2].Position);
        Console.WriteLine(nodes[3].Position);
        //Console.WriteLine(nodes.Count > 2026 ? nodes[2026].Position : nodes[7].Position);
        Console.WriteLine( nodes[2026].Position );
        return grid[n / 2, n / 2].ToString();
    }
}

public class Node
{
    public Node(long index)
    {
        Index = index;
    }

    public long Index;
    public (long, long) Position = (-1, -1);
    public List<long> Adj = new List<long>();
}
