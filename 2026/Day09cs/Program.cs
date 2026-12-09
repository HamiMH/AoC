using System.Diagnostics;

namespace Day09cs;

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
        int n = inputCol.Count;
        int m = inputCol[0].Length;
        Junc[,] juncs = new Junc[m + 2, n + 2];

        for (int i = 0; i < m + 2; i++)
            for (int j = 0; j < n + 2; j++)
                if (i == 0 || j == 0 || i == m + 1 || j == n + 1)
                    juncs[i, j] = new Junc('#');
                else
                    juncs[i, j] = new Junc(inputCol[j - 1][i - 1]);

        for (int j = 0; j < n + 2; j++)
        {
            for (int i = 0; i < m + 2; i++)
                Console.Write(juncs[i, j].JuncName);
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine();

        bool hadChange = true;
        while (hadChange)
        {
            hadChange = false;
            for (int i = 1; i < m + 1; i++)
                for (int j = 1; j < n + 1; j++)
                {
                    Junc juncOrigin = juncs[i, j];
                    if (juncOrigin.JuncName != '.')
                        continue;

                    JuncType[] hasConnection = { JuncType.Unknown, JuncType.Unknown, JuncType.Unknown, JuncType.Unknown };
                    int index = -1;
                    foreach ((int dx, int dy) in Junc.Directions)
                    {
                        index++;
                        Junc junc = juncs[i + dx, j + dy];
                        if (junc.JuncName == '.')
                            continue;
                        int dirIndex = Array.IndexOf(Junc.Directions, (dx, dy));
                        if (junc.HasConnection[(dirIndex + 2) % 4] == JuncType.Connect)
                            hasConnection[dirIndex] = JuncType.Connect;
                        else
                            hasConnection[dirIndex] = JuncType.Disconn;
                    }
                    Junc juncNew = new Junc(hasConnection);
                    if (juncNew.JuncName != '.')
                    {
                        juncs[i, j] = juncNew;
                        hadChange = true;
                    }
                }
        }

        for (int j = 0; j < n + 2; j++)
        {
            for (int i = 0; i < m + 2; i++)
                Console.Write(juncs[i, j].JuncName);
            Console.WriteLine();
        }

        long result = CalculateValue(juncs);
        return result.ToString();
    }

    private static Dictionary<char, long> Vals = new Dictionary<char, long>()
    {
        { '|', 2 },
        { '-', 3 },
        { 'F', 5 },
        { '7', 7 },
        { 'L', 11 },
        { 'J', 13 },
        { '#', 0 },
        { '.', 0 },
    };
    private static long CalculateValue(Junc[,] juncs)
    {
        long result = 0;
        for (int j = 0; j < juncs.GetLength(1); j++)
        {
            for (int i = 0; i < juncs.GetLength(0); i++)
            {
                long multipEfect = 1 + (i-1) * 1000 + (j-1) ;
                result += Vals[juncs[i, j].JuncName] * multipEfect;
            }
        }

        return result;
    }

    private static string GetResult2(List<string> inputCol)
    {
        return "";
    }
}

public enum JuncType
{
    Connect,
    Disconn,
    Unknown,
}

public class Junc
{
    public char JuncName;
    public static (int, int)[] Directions = { (1, 0), (0, 1), (-1, 0), (0, -1) };

    public JuncType[] HasConnection = new JuncType[4];

    public Junc(JuncType[] hasConnection)
    {
        int disconnCount = 0;
        foreach (var c in hasConnection)
            if (c == JuncType.Disconn)
                disconnCount++;
        if (disconnCount > 2)
        {
            SetConnection('#');
        }
        else if ((hasConnection[1] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[2] == JuncType.Disconn))
        {
            SetConnection('|');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[2] == JuncType.Connect) || (hasConnection[1] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            SetConnection('-');
        }
        else if ((hasConnection[1] == JuncType.Connect && hasConnection[2] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            SetConnection('7');
        }
        else if ((hasConnection[2] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[1] == JuncType.Disconn))
        {
            SetConnection('J');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[1] == JuncType.Disconn && hasConnection[2] == JuncType.Disconn))
        {
            SetConnection('L');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[1] == JuncType.Connect) || (hasConnection[2] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            SetConnection('F');
        }
        else
        {
            SetConnection('.');
        }
    }

    public Junc(char c)
    {
        SetConnection(c);
    }
    private void SetConnection(char c)
    {
        JuncName = c;
        switch (c)
        {
            case '|':
                HasConnection[1] = JuncType.Connect;
                HasConnection[3] = JuncType.Connect;
                HasConnection[0] = JuncType.Disconn;
                HasConnection[2] = JuncType.Disconn;
                break;
            case '-':
                HasConnection[0] = JuncType.Connect;
                HasConnection[2] = JuncType.Connect;
                HasConnection[1] = JuncType.Disconn;
                HasConnection[3] = JuncType.Disconn;
                break;
            case '7':
                HasConnection[1] = JuncType.Connect;
                HasConnection[2] = JuncType.Connect;
                HasConnection[0] = JuncType.Disconn;
                HasConnection[3] = JuncType.Disconn;
                break;
            case 'J':
                HasConnection[2] = JuncType.Connect;
                HasConnection[3] = JuncType.Connect;
                HasConnection[0] = JuncType.Disconn;
                HasConnection[1] = JuncType.Disconn;
                break;
            case 'L':
                HasConnection[0] = JuncType.Connect;
                HasConnection[3] = JuncType.Connect;
                HasConnection[1] = JuncType.Disconn;
                HasConnection[2] = JuncType.Disconn;
                break;
            case 'F':
                HasConnection[0] = JuncType.Connect;
                HasConnection[1] = JuncType.Connect;
                HasConnection[2] = JuncType.Disconn;
                HasConnection[3] = JuncType.Disconn;
                break;
            case '#':
                HasConnection[0] = JuncType.Disconn;
                HasConnection[1] = JuncType.Disconn;
                HasConnection[2] = JuncType.Disconn;
                HasConnection[3] = JuncType.Disconn;
                break;
            case '.':
                HasConnection[0] = JuncType.Unknown;
                HasConnection[1] = JuncType.Unknown;
                HasConnection[2] = JuncType.Unknown;
                HasConnection[3] = JuncType.Unknown;
                break;
            default:
                throw new Exception("Unknown junction type: " + c);
        }
    }
}