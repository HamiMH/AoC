using System.Diagnostics;

namespace Day09cs_3;

internal class Program
{
    static void Main(string[] args)
    {
        var thread = new Thread(() => Run(args), 16 * 1024 * 1024);
        thread.Start();
        thread.Join();
    }
    static void Run(string[] args)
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



    private static Junc[,] LoadInput(List<string> inputCol)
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

        return juncs;
    }

    private static void PrintIt(Junc[,] juncs)
    {
        for (int j = 0; j < juncs.GetLength(1); j++)
        {
            for (int i = 0; i < juncs.GetLength(0); i++)
                Console.Write(juncs[i, j].JuncName);
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine();
    }
    private static void PrintItI(int[,] juncs)
    {
        for (int j = 0; j < juncs.GetLength(1); j++)
        {
            for (int i = 0; i < juncs.GetLength(0); i++)
                Console.Write($"{juncs[i, j],-4},");
            Console.WriteLine();
        }
        Console.WriteLine();
        Console.WriteLine();
    }
    private static bool FillAllEasy(Junc[,] juncs)
    {
        bool hadChange = true;
        while (hadChange)
        {
            hadChange = false;
            for (int i = 1; i < juncs.GetLength(0); i++)
                for (int j = 1; j < juncs.GetLength(1); j++)
                {
                    if (i == 10 && j == 4)
                    {
                        int a = 5;
                    }
                    Junc juncOrigin = juncs[i, j];
                    if (juncOrigin.JuncName != '.')
                        continue;

                    int index = -1;
                    foreach ((int dx, int dy) in Junc.Directions)
                    {
                        index++;
                        Junc junc = juncs[i + dx, j + dy];

                        int dirIndex = Array.IndexOf(Junc.Directions, (dx, dy));
                        if (junc.HasConnection[(dirIndex + 2) % 4] != JuncType.Unknown)
                        {
                            hadChange |= juncOrigin.HasConnection[dirIndex] != junc.HasConnection[(dirIndex + 2) % 4];
                            juncOrigin.HasConnection[dirIndex] = junc.HasConnection[(dirIndex + 2) % 4];
                        }
                    }
                    if (!juncOrigin.Refresh())
                        return false;
                }
        }
        return true;
    }
    private static bool ResolveOneNode(int i, int j, Junc[,] juncs)
    {
        Junc juncOrigin = juncs[i, j];
        if (juncOrigin.JuncName != '.')
            return false; ;

        int index = -1;
        foreach ((int dx, int dy) in Junc.Directions)
        {
            index++;
            Junc junc = juncs[i + dx, j + dy];

            int dirIndex = Array.IndexOf(Junc.Directions, (dx, dy));
            if (junc.HasConnection[(dirIndex + 2) % 4] != JuncType.Unknown)
            {
                juncOrigin.HasConnection[dirIndex] = junc.HasConnection[(dirIndex + 2) % 4];
            }
        }
        if (!juncOrigin.Refresh())
            return false;


        return true;
    }
    private static void CoppyFromTo(Junc[,] juncsFrom, Junc[,] juncsTo)
    {

        for (int i = 0; i < juncsFrom.GetLength(0); i++)
            for (int j = 0; j < juncsFrom.GetLength(1); j++)
                juncsTo[i, j] = new Junc(juncsFrom[i, j]);
    }
    private static Junc[,] CreateCopy(Junc[,] juncsFrom)
    {
        Junc[,] juncsTo = new Junc[juncsFrom.GetLength(0), juncsFrom.GetLength(1)];
        for (int i = 0; i < juncsFrom.GetLength(0); i++)
            for (int j = 0; j < juncsFrom.GetLength(1); j++)
                juncsTo[i, j] = new Junc(juncsFrom[i, j]);
        return juncsTo;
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

    private static List<char> PossibleChars = new List<char>()
    {
        { '|'},
        { '-'},
        { 'F'},
        { '7'},
        { 'L'},
        { 'J'},
        { '#'},
        { '.' },
    };
    private static List<Junc> PossibleJuncs = new List<Junc>()
    {
        new Junc('|'),
        new Junc('-'),
        new Junc('F'),
        new Junc('7'),
        new Junc('L'),
        new Junc('J'),
    };
    private static long CalculateValue(Junc[,] juncs)
    {
        long result = 0;
        for (int j = 0; j < juncs.GetLength(1); j++)
        {
            for (int i = 0; i < juncs.GetLength(0); i++)
            {
                long multipEfect = 1 + (i - 1) * 1000 + (j - 1);
                result += Vals[juncs[i, j].JuncName] * multipEfect;
            }
        }

        return result;
    }

    private static string GetResult1(List<string> inputCol)
    {
        Junc[,] juncs = LoadInput(inputCol);

        //PrintIt(juncs);
        FillAllEasy(juncs);

        //PrintIt(juncs);

        long result = CalculateValue(juncs);
        return result.ToString();
    }
    private static int numOfNonWall = 0;
    private static int maxFilled = 0;
    private static string GetResult2(List<string> inputCol)
    {
        Junc[,] juncs = LoadInput(inputCol);

        int[,] ff = new int[juncs.GetLength(0), juncs.GetLength(1)];

        //PrintIt(juncs);
        FillAllEasy(juncs);
        //Junc[,] juncsResult = new Junc[juncs.GetLength(0), juncs.GetLength(1)];
        for (int i = 0; i < juncs.GetLength(0); i++)
            for (int j = 0; j < juncs.GetLength(1); j++)
            {
                if (juncs[i, j].JuncName != '#')
                {
                    numOfNonWall++;
                    ff[i, j] = -2;
                }
                else
                {
                    ff[i, j] = -1;
                }
            }

        //AddPart(0, 0, juncs, ref juncsResult);
        ff[1, 1] = 0;
        AddPart((1, 1), (2, 1), juncs, 1, (1, 1), ff);

        PrintIt(juncs);

        long result = CalculateValue(juncs);
        return result.ToString();
    }

    private static bool IsOnEdge((int, int) newXX, Junc[,] juncs)
    {
        (int newX, int newY) = newXX;
        if (newX == 1 || newY == 1 || newX == juncs.GetLength(0) - 2 || newY == juncs.GetLength(1) - 2)
            return true;
        return false;
    }

    private static bool AddPart((int, int) oldXX, (int, int) newXX, Junc[,] juncs, int filled, (int, int) lastEdge, int[,] ff)
    {
        if (filled == numOfNonWall)
            return true;
        if (newXX == (1, 1))
            return false;

        if (filled > maxFilled)
        {
            maxFilled = filled;
            Console.WriteLine(DateTime.Now.ToString("HH:mm:ss") + " " + maxFilled + " of " + numOfNonWall);
        }

        (int oldX, int oldY) = oldXX;
        (int newX, int newY) = newXX;
        if (IsOnEdge(newXX, juncs))
        {
            int dx = newX - lastEdge.Item1;
            int dy = newY - lastEdge.Item2;
            if (dx != 0 && dy != 0)
                return false;
            if (dx != 0)
                dx = dx / Math.Abs(dx);
            if (dy != 0)
                dy = dy / Math.Abs(dy);
            int xIter = lastEdge.Item1 + dx;
            int yIter = lastEdge.Item2 + dy;
            while (true)
            {
                if (xIter == newX && yIter == newY)
                    break;
                if (juncs[xIter, yIter].JuncName != '#')
                    return false;
                xIter += dx;
                yIter += dy;
            }
            lastEdge = newXX;
        }

        ff[newX, newY] = filled;

        if (TestItIsClosed(oldXX, newXX, juncs, ff, filled))
        {
            ff[newX, newY] = -1;
            return false;
        }

        if (juncs[newX, newY].JuncName != '.')
        {
            bool retval = AddPart(newXX, GetNext(oldXX, newXX, juncs), juncs, filled + 1, lastEdge, ff);
            ff[newX, newY] = -1;
            return retval;
        }

        //PrintIt(juncs);

        for (int type = 0; type < PossibleJuncs.Count; type++)
        {
            juncs[newX, newY] = new Junc('.');
            ResolveOneNode(newX, newY, juncs);
            if (juncs[newX, newY].IsCompatibleWith(PossibleJuncs[type]))
            {
                juncs[newX, newY] = new Junc(PossibleJuncs[type]);

                if (AddPart(newXX, GetNext(oldXX, newXX, juncs), juncs, filled + 1, lastEdge, ff))
                {
                    ff[newX, newY] = -1;
                    return true;
                }
            }
        }
        juncs[newX, newY] = new Junc('.');
        ff[newX, newY] = -1;
        return false;
    }

    private static bool TestItIsClosed((int, int) oldXX, (int, int) newXX, Junc[,] juncs, int[,] ff, int filled)
    {
        //return false;
        (int oldX, int oldY) = oldXX;
        (int newX, int newY) = newXX;
        int dx = newX - oldX;
        int dy = newY - oldY;
        List<(int, int)> testDir;
        if (dx == 0)
            testDir = new List<(int, int)> { (-1, dy), (0, dy), (1, dy), };
        else if (dy == 0)
            testDir = new List<(int, int)> { (dx, -1), (dx, 0), (dx, 1), };
        //if (dx == 0)
        //    testDir = new List<(int, int)> { (0, dy), };
        //else if (dy == 0)
        //    testDir = new List<(int, int)> { (dx, 0), };
        else
            throw new Exception();

        int maxInd = -1;
        foreach ((int ddx, int ddy) in testDir)
            maxInd = Math.Max(maxInd, ff[newX + ddx, newY + ddy]);

        //int maxInd = ff[newX + dx, newY + dy];

        if (maxInd == -1 || maxInd == -2)
            return false;

        if (maxInd >= filled)
            throw new Exception();

        int nowIndex = filled;
        int nowX = newX;
        int nowY = newY;
        while (nowIndex > maxInd + 1)
        {
            if (nowIndex != filled)
            {
                if (juncs[nowX, nowY].JuncName == '-' && ff[nowX, nowY + 1] == -1 && ff[nowX, nowY - 1] == -1)
                    return true;
                if (juncs[nowX, nowY].JuncName == '|' && ff[nowX - 1, nowY] == -1 && ff[nowX + 1, nowY] == -1)
                    return true;
            }
            if (ff[nowX, nowY + 1] == (nowIndex - 1))
                nowY++;
            else if (ff[nowX, nowY - 1] == (nowIndex - 1))
                nowY--;
            else if (ff[nowX + 1, nowY] == (nowIndex - 1))
                nowX++;
            else if (ff[nowX - 1, nowY] == (nowIndex - 1))
                nowX--;
            else
                throw new Exception();
            nowIndex--;
        }
        return false;
    }

    static int remaining = int.MaxValue;

    private static (int, int) GetNext((int, int) last, (int, int) now, Junc[,] juncs)
    {
        try
        {

            (int, int) dir = (now.Item1 - last.Item1, now.Item2 - last.Item2);
            Junc junc = juncs[now.Item1, now.Item2];
            if (junc.JuncName == '.')
                return now;
            (int ndx, int ndy) = junc.GetNewDir(dir);
            last = now;
            return (now.Item1 + ndx, now.Item2 + ndy);
        }
        catch (Exception)
        {
            PrintIt(juncs);
            throw;
        }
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

    public Junc(Junc origin)
    {
        JuncName = origin.JuncName;
        HasConnection[0] = origin.HasConnection[0];
        HasConnection[1] = origin.HasConnection[1];
        HasConnection[2] = origin.HasConnection[2];
        HasConnection[3] = origin.HasConnection[3];
    }

    public Junc(JuncType[] hasConnection)
    {
        SetUpFromConnections(hasConnection);
    }
    private bool SetUpFromConnections(JuncType[] hasConnection)
    {
        int disconnCount = 0;
        foreach (var c in hasConnection)
            if (c == JuncType.Disconn)
                disconnCount++;
        if (disconnCount > 2)
        {
            SetConnection('#');
            return false;
        }
        else if ((hasConnection[1] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[2] == JuncType.Disconn))
        {
            if (hasConnection[1] == JuncType.Disconn || hasConnection[3] == JuncType.Disconn || hasConnection[0] == JuncType.Connect || hasConnection[2] == JuncType.Connect)
                return false;
            SetConnection('|');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[2] == JuncType.Connect) || (hasConnection[1] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            if ((hasConnection[0] == JuncType.Disconn || hasConnection[2] == JuncType.Disconn) || (hasConnection[1] == JuncType.Connect || hasConnection[3] == JuncType.Connect))
                return false;
            SetConnection('-');
        }
        else if ((hasConnection[1] == JuncType.Connect && hasConnection[2] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            if ((hasConnection[1] == JuncType.Disconn || hasConnection[2] == JuncType.Disconn) || (hasConnection[0] == JuncType.Connect || hasConnection[3] == JuncType.Connect))
                return false;
            SetConnection('7');
        }
        else if ((hasConnection[2] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[0] == JuncType.Disconn && hasConnection[1] == JuncType.Disconn))
        {
            if ((hasConnection[2] == JuncType.Disconn || hasConnection[3] == JuncType.Disconn) || (hasConnection[0] == JuncType.Connect || hasConnection[1] == JuncType.Connect))
                return false;
            SetConnection('J');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[3] == JuncType.Connect) || (hasConnection[1] == JuncType.Disconn && hasConnection[2] == JuncType.Disconn))
        {
            if ((hasConnection[0] == JuncType.Disconn || hasConnection[3] == JuncType.Disconn) || (hasConnection[1] == JuncType.Connect || hasConnection[2] == JuncType.Connect))
                return false;
            SetConnection('L');
        }
        else if ((hasConnection[0] == JuncType.Connect && hasConnection[1] == JuncType.Connect) || (hasConnection[2] == JuncType.Disconn && hasConnection[3] == JuncType.Disconn))
        {
            if ((hasConnection[0] == JuncType.Disconn || hasConnection[1] == JuncType.Disconn) || (hasConnection[2] == JuncType.Connect || hasConnection[3] == JuncType.Connect))
                return false;
            SetConnection('F');
        }
        return true;
        //else
        //{
        //    SetConnection('.');
        //}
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

    internal bool Refresh()
    {
        return SetUpFromConnections(HasConnection);
    }

    internal bool IsCompatibleWith(Junc junc)
    {
        //Refresh();
        for (int i = 0; i < 4; i++)
        {
            if (HasConnection[i] == JuncType.Unknown || junc.HasConnection[i] == HasConnection[i])
                continue;
            return false;
        }
        return true;
    }

    internal (int, int) GetNewDir((int, int) dir)
    {
        (int dx, int dy) = dir;
        switch (JuncName)
        {
            case '|':
                if (dx != 0 || dy == 0)
                    throw new Exception("Bad direction for type: " + JuncName);
                return dir;
            case '-':
                if (dy != 0 || dx == 0)
                    throw new Exception("Bad direction for type: " + JuncName);
                return dir;

            case '7':
                if (dx == 1)
                    return (0, 1);
                else
                    return (-1, 0);
                throw new Exception("Bad direction for type: " + JuncName);
            case 'J':
                if (dx == 1)
                    return (0, -1);
                else
                    return (-1, 0);
                throw new Exception("Bad direction for type: " + JuncName);
            case 'L':
                if (dx == -1)
                    return (0, -1);
                else
                    return (1, 0);
                throw new Exception("Bad direction for type: " + JuncName);
            case 'F':
                if (dx == -1)
                    return (0, 1);
                else
                    return (1, 0);
                throw new Exception("Bad direction for type: " + JuncName);
            default:
                throw new Exception("Unknown junction type: " + JuncName);

        }
    }
}