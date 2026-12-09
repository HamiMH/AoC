using System.Diagnostics;
using static Day09cs_2.Program;

namespace Day09cs_2;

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
    private static string GetResult2(List<string> inputCol)
    {
        Junc[,] juncs = LoadInput(inputCol);

        //PrintIt(juncs);
        FillAllEasy(juncs);
        Junc[,] juncsResult = new Junc[juncs.GetLength(0), juncs.GetLength(1)];
        for (int i = 1; i < juncs.GetLength(0); i++)
            for (int j = 1; j < juncs.GetLength(1); j++)
                if (juncs[i, j].JuncName != '#')
                    numOfNonWall++;

        CoppyFromTo(juncs, juncsResult);
        //AddPart(0, 0, juncs, ref juncsResult);
        AddPart2(1, 1, juncs, ref juncsResult);

        PrintIt(juncsResult);

        long result = CalculateValue(juncsResult);
        return result.ToString();
    }

    private static bool AddPart(int indX, int indY, Junc[,] juncs, ref Junc[,] juncsResult)
    {
        //Console.WriteLine("AddPart " + (indX, indY));
        //PrintIt(juncs);
        for (int j = indY; j < juncs.GetLength(1); j++)
        {
            for (int i = 0; i < juncs.GetLength(0); i++)
            {
                Junc junc = juncs[i, j];
                if (junc.JuncName != '.')
                    continue;
                for (int type = 0; type < PossibleJuncs.Count; type++)
                {
                    if (junc.IsCompatibleWith(PossibleJuncs[type]))
                    {
                        //Console.WriteLine("Compatible");
                        Junc[,] juncNew = CreateCopy(juncs);
                        juncNew[i, j] = new Junc(PossibleJuncs[type]);
                        if (!FillAllEasy(juncNew))
                            continue;

                        int filledVal = AllFilledCorrect2(juncNew);
                        if (filledVal == 1)
                        {
                            juncsResult = juncNew;
                            return true;
                        }
                        else if (filledVal == -1)
                        {
                            continue;
                        }
                        if (AddPart(i, j, juncNew, ref juncsResult))
                            return true;
                    }
                }
                return false;
            }
        }
        return false;
    }
    private static bool AddPart2(int i, int j, Junc[,] juncs, ref Junc[,] juncsResult)
    {
        //PrintIt(juncs);
        Junc junc = juncs[i, j];
        if (junc.JuncName != '.')
        {
            (int, int) newXY = AllFilledCorrect3(juncs);
            i = newXY.Item1;
            j = newXY.Item2;
        }
        junc = juncs[i, j];
        //PrintIt(juncs);
        for (int type = 0; type < PossibleJuncs.Count; type++)
        {
            if (junc.IsCompatibleWith(PossibleJuncs[type]))
            {
                //Console.WriteLine("Compatible");
                Junc[,] juncNew = CreateCopy(juncs);
                juncNew[i, j] = new Junc(PossibleJuncs[type]);
                if (!FillAllEasy(juncNew))
                    continue;
                //PrintIt(juncNew);
                (int, int) newXY = AllFilledCorrect3(juncNew);
                (int newX, int newY) = newXY;

                if (newXY == (1, 1))
                {
                    juncsResult = juncNew;
                    return true;
                }
                if (newXY == (0, 0))
                    continue;
                if (AddPart2(newX, newY, juncNew, ref juncsResult))
                    return true;
            }
        }
        return false;
    }
    static int remaining = int.MaxValue;
    private static int AllFilledCorrect2(Junc[,] juncs)
    {
        try
        {
            int filledSpace = 0;
            (int, int) last = (1, 1);
            (int, int) now = (2, 1);
            while (now != (1, 1))
            {
                (int, int) dir = (now.Item1 - last.Item1, now.Item2 - last.Item2);
                Junc junc = juncs[now.Item1, now.Item2];
                if (junc.JuncName == '.')
                    return 0;
                (int ndx, int ndy) = junc.GetNewDir(dir);
                last = now;
                now = (now.Item1 + ndx, now.Item2 + ndy);
                filledSpace++;
            }
            filledSpace++;
            if (numOfNonWall - filledSpace < remaining)
            {
                remaining = numOfNonWall - filledSpace;
                Console.WriteLine(remaining);
            }
            if (numOfNonWall == filledSpace)
                return 1;
            //PrintIt(juncs);
            return -1;
        }
        catch (Exception e)
        {
            PrintIt(juncs);
            throw;
        }
    }
    private static (int, int) AllFilledCorrect3(Junc[,] juncs)
    {
        try
        {
            int filledSpace = 0;
            (int, int) last = (1, 1);
            (int, int) now = (2, 1);
            while (now != (1, 1))
            {
                (int, int) dir = (now.Item1 - last.Item1, now.Item2 - last.Item2);
                Junc junc = juncs[now.Item1, now.Item2];
                if (junc.JuncName == '.')
                    return now;
                (int ndx, int ndy) = junc.GetNewDir(dir);
                last = now;
                now = (now.Item1 + ndx, now.Item2 + ndy);
                filledSpace++;
            }
            filledSpace++;
            if (numOfNonWall - filledSpace < remaining)
            {
                remaining = numOfNonWall - filledSpace;
                Console.WriteLine(remaining);
            }
            if (numOfNonWall == filledSpace)
                return (1, 1);
            //PrintIt(juncs);
            return (0, 0);
        }
        catch (Exception e)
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