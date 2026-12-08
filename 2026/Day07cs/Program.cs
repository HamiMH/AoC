using System.Diagnostics;
using System.Xml.Linq;

namespace Day07cs;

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
        Dictionary<string, INode> nodePlaces = new Dictionary<string, INode>();
        foreach (string line in inputCol)
        {
            string[] lparts = line.Split(" ");
            string name = lparts[0];
            if (lparts[2] == "at")
            {
                nodePlaces[name] = new NodePlace(name, lparts[3]);
            }
            else if (lparts[2] == "between")
            {
                nodePlaces[name] = new NodeBetween(name, lparts[3], lparts[5]);
            }
            else
            {
                nodePlaces[name] = new NodeOffset(name, lparts[2], lparts[4]);

            }
        }
        return "";
        //return nodePlaces["SHOVEL"].GetCoord(nodePlaces).ToString();
    }

    private static string GetResult2(List<string> inputCol)
    {
        Dictionary<string, List<INode>> nodePlaces = new Dictionary<string, List<INode>>();
        foreach (string line in inputCol)
        {
            string[] lparts = line.Split(" ");
            string name = lparts[0];
            if (lparts[2] == "at")
            {
                if (!nodePlaces.ContainsKey(name))
                    nodePlaces[name] = new List<INode>();

                nodePlaces[name].Add(new NodePlace(name, lparts[3]));
            }
            else if (lparts[2] == "between")
            {
                if (!nodePlaces.ContainsKey(name))
                    nodePlaces[name] = new List<INode>();
                if (!nodePlaces.ContainsKey(lparts[3]))
                    nodePlaces[lparts[3]] = new List<INode>();
                if (!nodePlaces.ContainsKey(lparts[5]))
                    nodePlaces[lparts[5]] = new List<INode>();

                nodePlaces[name].Add(new NodeBetween(name, lparts[3], lparts[5]));
                nodePlaces[lparts[3]].Add(new NodeFromBetween(name, lparts[3], lparts[5]));
                nodePlaces[lparts[5]].Add(new NodeFromBetween(name, lparts[5], lparts[3]));
            }
            else
            {
                if (!nodePlaces.ContainsKey(name))
                    nodePlaces[name] = new List<INode>();
                if (!nodePlaces.ContainsKey(lparts[4]))
                    nodePlaces[lparts[4]] = new List<INode>();

                nodePlaces[name].Add(new NodeOffset(name, lparts[2], lparts[4]));
                nodePlaces[lparts[4]].Add(new NodeOffset(lparts[4], lparts[2], name, -1));

            }
        }
        HashSet<string> hs = new HashSet<string>();
        return nodePlaces["X"].First().GetCoord(nodePlaces, hs).ToString();
    }
}

public interface INode
{
    public (long, long) GetCoord(Dictionary<string, List<INode>> nodePlaces, HashSet<string> hs);
}

public class NodePlace : INode
{
    public string Name { get; set; }
    public long X { get; set; }
    public long Y { get; set; }

    public NodePlace(string name, string coorStr)
    {
        Name = name;
        string[] parts = coorStr.Split(",");
        X = long.Parse(parts[0]);
        Y = long.Parse(parts[1]);
    }

    public (long, long) GetCoord(Dictionary<string, List<INode>> nodePlaces, HashSet<string> hs)
    {
        Console.WriteLine("NodePlace for " + Name + " called.");
        Console.WriteLine("Name: " + Name + " calculated to:" + (X, Y));
        return (X, Y);
    }
}

public class NodeBetween : INode
{
    public string Name { get; set; }
    public string FirstNode { get; set; }
    public string SecondNode { get; set; }
    (long, long) RetVal = (long.MinValue, long.MinValue);
    public NodeBetween(string name, string first, string second)
    {
        Name = name;
        FirstNode = first;
        SecondNode = second;
    }

    public (long, long) GetCoord(Dictionary<string, List<INode>> nodePlaces, HashSet<string> hs)
    {
        Console.WriteLine("NodeBetween for " + Name + " called.");
        if (hs.Contains(Name))
        {
            return RetVal;
        }
        hs.Add(Name);
        try
        {

            if (RetVal != (long.MinValue, long.MinValue))
                return RetVal;
            (long, long) xx1 = (long.MinValue, long.MinValue);
            (long, long) yy1 = (long.MinValue, long.MinValue);

            IEnumerable<INode> attendFirstNodes = nodePlaces[FirstNode];
            foreach (var node in attendFirstNodes)
            {
                xx1 = node.GetCoord(nodePlaces, hs);
                if (xx1 != (long.MinValue, long.MinValue))
                    break;
            }
            IEnumerable<INode> attendSecondNodes = nodePlaces[SecondNode];
            foreach (var node in attendSecondNodes)
            {
                yy1 = node.GetCoord(nodePlaces, hs);
                if (yy1 != (long.MinValue, long.MinValue))
                    break;
            }
            if (xx1 == (long.MinValue, long.MinValue) || yy1 == (long.MinValue, long.MinValue))
                return (long.MinValue, long.MinValue);
            (long x1, long y1) = xx1;
            (long x2, long y2) = yy1;
            RetVal = ((x1 + x2) / 2, (y1 + y2) / 2);
            Console.WriteLine("Name: " + Name + " calculated to:" + RetVal);
            hs.Remove(Name);
            return RetVal;
        }
        finally
        {
            hs.Remove(Name);
        }
    }
}

public class NodeFromBetween : INode
{
    public string MiddleNode { get; set; }
    public string KnownNode { get; set; }
    public string UnknownNode { get; set; }
    (long, long) RetVal = (long.MinValue, long.MinValue);


    public NodeFromBetween(string middle, string known, string unknown)
    {
        MiddleNode = middle;
        KnownNode = known;
        UnknownNode = unknown;
    }

    public (long, long) GetCoord(Dictionary<string, List<INode>> nodePlaces, HashSet<string> hs)
    {
        Console.WriteLine("NodeFromBetween for " + UnknownNode + " called.");

        if (hs.Contains(UnknownNode))
        {
            return RetVal;
        }
        hs.Add(UnknownNode);
        try
        {
            if (RetVal != (long.MinValue, long.MinValue))
                return RetVal;
            (long, long) m = (long.MinValue, long.MinValue);
            (long, long) k = (long.MinValue, long.MinValue);
            IEnumerable<INode> attendNodesMiddle = nodePlaces[MiddleNode];
            foreach (var node in attendNodesMiddle)
            {
                m = node.GetCoord(nodePlaces, hs);
                if (m != (long.MinValue, long.MinValue))
                    break;
            }

            IEnumerable<INode> attendKnownMiddle = nodePlaces[KnownNode];
            foreach (var node in attendKnownMiddle)
            {
                k = node.GetCoord(nodePlaces, hs);
                if (k != (long.MinValue, long.MinValue))
                    break;
            }
            if (m == (long.MinValue, long.MinValue) || k == (long.MinValue, long.MinValue))
                return (long.MinValue, long.MinValue);
            (long mx, long my) = m;
            (long kx, long ky) = k;
            (long v1, long v2) = (mx - kx, my - ky);
            RetVal = (v1 + kx, v2 + ky);
            Console.WriteLine("Name: " + UnknownNode + " calculated to:" + RetVal);

            return RetVal;
        }
        finally
        {
            hs.Remove(UnknownNode);
        }
    }
}

public class NodeOffset : INode
{

    public string Name { get; set; }
    public string OriginNode { get; set; }
    public long OffsetX { get; set; }
    public long OffseY { get; set; }
    (long, long) RetVal = (long.MinValue, long.MinValue);

    public NodeOffset(string name, string offset, string originNode, long multi = 1)
    {
        Name = name;
        OriginNode = originNode;
        string[] parts = offset.Split(",");
        OffsetX = long.Parse(parts[0]) * multi;
        OffseY = long.Parse(parts[1]) * multi;
    }

    public (long, long) GetCoord(Dictionary<string, List<INode>> nodePlaces, HashSet<string> hs)
    {
        Console.WriteLine("NodeOffset for " + Name + " called.");

        if (RetVal != (long.MinValue, long.MinValue))
            return RetVal;

        if (hs.Contains(Name))
        {
            return RetVal;
        }
        hs.Add(Name);
        try
        {
            (long, long) xx = (long.MinValue, long.MinValue);
            Console.WriteLine("NodeOffset for " + Name + " -> " + OriginNode);
            IEnumerable<INode> attendNodes = nodePlaces[OriginNode];
            foreach (var node in attendNodes)
            {
                xx = node.GetCoord(nodePlaces, hs);
                if (xx != (long.MinValue, long.MinValue))
                    break;
            }
            if (xx == (long.MinValue, long.MinValue))
                return (long.MinValue, long.MinValue);
            (long x, long y) = xx;

            RetVal = (x + OffsetX, y + OffseY);
            Console.WriteLine("Name: " + Name + " calculated to:" + RetVal);
            return RetVal;
        }
        finally
        {
            hs.Remove(Name);
        }
    }
}
