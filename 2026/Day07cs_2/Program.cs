using System.Diagnostics;
using System.Text;
using System.Xml.Linq;

namespace Day07cs_2;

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
        Dictionary<string, (long, long)> nodeValues = new Dictionary<string, (long, long)>();

        List<INode> nodeList = new List<INode>();
        foreach (string line in inputCol)
        {
            string[] lparts = line.Split(" ");
            string name = lparts[0];
            if (lparts[2] == "at")
            {
                nodeList.Add(new NodePlace(name, lparts[3]));
            }
            else if (lparts[2] == "between")
            {

                nodeList.Add(new NodeBetween(name, lparts[3], lparts[5]));
            }
            else
            {
                nodeList.Add(new NodeOffset(name, lparts[2], lparts[4]));
            }
        }
        while (true)
        {
            bool anyChange = false;
            foreach (INode node in nodeList)
            {
                anyChange |= node.GetCoord(nodeValues);
            }
            if (!anyChange)
                break;
        }
        //foreach (var kvp in nodeValues)
        //{
        //    Console.WriteLine($"{kvp.Key}: ({kvp.Value.Item1}, {kvp.Value.Item2})");
        //}
        return nodeValues["SHOVEL"].ToString();
    }

    private static string GetResult2(List<string> inputCol)
    {
        StringBuilder stb = new StringBuilder();

        HashSet<string> vars = new();
        bool first = true;
        stb.Append("Solve[");
        foreach (string line in inputCol)
        {
            if (!first)
                stb.Append(" && ");
            first = false;
            string[] lparts = line.Split(" ");
            string name = lparts[0];
            if (lparts[2] == "at")
            {
                string[] parts = lparts[3].Split(",");
                long X = long.Parse(parts[0]);
                long Y = long.Parse(parts[1]);
                string sss = name.ToLower() + " == " + X + " + (" + Y + " I)";
                stb.Append(sss);
                vars.Add(name.ToLower());
            }
            else if (lparts[2] == "between")
            {
                string sss = "2 " + name.ToLower() + " == " + lparts[3].ToLower() + " + " + lparts[5].ToLower();
                vars.Add(name.ToLower());
                vars.Add(lparts[3].ToLower());
                vars.Add(lparts[5].ToLower());
                stb.Append(sss);
            }
            else
            {
                string[] parts = lparts[2].Split(",");
                long X = long.Parse(parts[0]);
                long Y = long.Parse(parts[1]);

                string sss = name.ToLower() + " == " + X + " + (" + Y + " I)" + " + " + lparts[4].ToLower();
                vars.Add(name.ToLower());
                vars.Add(lparts[4].ToLower());
                stb.Append(sss);

            }
        }

        stb.Append(", {");
        first = true;
        foreach (string line in vars)
        {
            if (!first)
                stb.Append(", ");
            first = false;
            stb.Append(line);
        }
        stb.Append("}]");
        return stb.ToString();
    }
}

public interface INode
{
    public bool GetCoord(Dictionary<string, (long, long)> nodeValues);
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

    public bool GetCoord(Dictionary<string, (long, long)> nodeValue)
    {
        if (nodeValue.ContainsKey(Name))
            return false;
        nodeValue[Name] = (X, Y);
        return true;
    }
}

public class NodeBetween : INode
{
    public string Name { get; set; }
    public string FirstNode { get; set; }
    public string SecondNode { get; set; }
    public NodeBetween(string name, string first, string second)
    {
        Name = name;
        FirstNode = first;
        SecondNode = second;
    }

    public bool GetCoord(Dictionary<string, (long, long)> nodeValue)
    {
        if (nodeValue.ContainsKey(Name))
            return false;
        if (!nodeValue.ContainsKey(FirstNode) || !nodeValue.ContainsKey(SecondNode))
            return false;
        (long x1, long y1) = nodeValue[FirstNode];
        (long x2, long y2) = nodeValue[SecondNode];
        nodeValue[Name] = ((x1 + x2) / 2, (y1 + y2) / 2);
        return true;
    }
}

public class NodeFromBetween : INode
{
    public string MiddleNode { get; set; }
    public string KnownNode { get; set; }
    public string UnknownNode { get; set; }


    public NodeFromBetween(string unknown, string middle, string known)
    {
        UnknownNode = unknown;
        MiddleNode = middle;
        KnownNode = known;
    }

    public bool GetCoord(Dictionary<string, (long, long)> nodeValue)
    {
        if (nodeValue.ContainsKey(UnknownNode))
            return false;
        if (!nodeValue.ContainsKey(MiddleNode) || !nodeValue.ContainsKey(KnownNode))
            return false;
        (long mx, long my) = nodeValue[MiddleNode];
        (long kx, long ky) = nodeValue[KnownNode];
        (long v1, long v2) = (mx - kx, my - ky);
        nodeValue[UnknownNode] = (v1 + mx, v2 + my);
        return true;
    }
}

public class NodeOffset : INode
{

    public string Name { get; set; }
    public string OriginNode { get; set; }
    public long OffsetX { get; set; }
    public long OffseY { get; set; }

    public NodeOffset(string name, string offset, string originNode, long multi = 1)
    {
        Name = name;
        OriginNode = originNode;
        string[] parts = offset.Split(",");
        OffsetX = long.Parse(parts[0]) * multi;
        OffseY = long.Parse(parts[1]) * multi;
    }

    public bool GetCoord(Dictionary<string, (long, long)> nodeValue)
    {
        if (nodeValue.ContainsKey(Name))
            return false;
        if (!nodeValue.ContainsKey(OriginNode))
            return false;

        (long x, long y) = nodeValue[OriginNode];
        nodeValue[Name] = (x + OffsetX, y + OffseY);
        return true;
    }
}