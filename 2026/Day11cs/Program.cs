using System.Diagnostics;

namespace Day11cs;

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
        List<Executor> opers = new();
        foreach (string col in inputCol)
        {
            opers.Add(new Executor(col));
        }
        long acc = 2026;
        foreach (Executor op in opers)
        {
            acc = op.Exec(acc);
        }
        return acc.ToString();
    }

    private static string GetResult2(List<string> inputCol)
    {
        List<Executor> opers = new();
        foreach (string col in inputCol)
        {
            opers.Add(new Executor(col));
        }
        HashSet<long> accs = new HashSet<long> { 2026 };
        opers.Reverse();
        int remain = opers.Count;
        foreach (Executor op in opers)
        {
            Console.WriteLine($"{remain} remains, accs size: {accs.Count}");
            accs = op.ExecInv(accs);
            remain--;
        }
        //HashSet<long> hs = new HashSet<long>(accs);
        return accs.Count.ToString();
    }
}

public class Executor
{
    IOper Oper;
    Condition Cond;
    public Executor(string col)
    {
        string[] split = col.Split(' ');
        if (split[3][0] == '+')
            Oper = new Plus(split);
        else if (split[3][0] == '-')
            Oper = new Minus(split);
        else
            throw new Exception();
        if (split.Length > 5)
        {
            Cond = new Condition(split[7][0], long.Parse(split[8]));
        }
        else
        {
            Cond = new Condition('.', 0);
        }
    }

    public long Exec(long acc)
    {
        if (!Cond.Eval(acc))
            return acc;
        return Oper.Exec(acc);
    }
    public HashSet<long> ExecInv(HashSet<long> accs)
    {
        HashSet<long> values = new HashSet<long>();

        foreach (long acc in accs)
        {
            long prevAcc = Oper.ExecInv(acc);
            if (Cond.Eval(prevAcc))
                values.Add(prevAcc);

            if (!Cond.Eval(acc))
                values.Add(acc);
        }

        return values;
    }
}

public interface IOper
{
    public long Exec(long acc);
    public long ExecInv(long acc);
}



public class Plus : IOper
{
    long X;
    public Plus(string[] split)
    {
        X = long.Parse(split[4]);
    }
    public long Exec(long acc)
    {
        return acc + X;
    }
    public long ExecInv(long acc)
    {
        return acc - X;
    }
}
public class Minus : IOper
{
    long X;
    public Minus(string[] split)
    {
        X = long.Parse(split[2]);
    }
    public long Exec(long acc)
    {
        return X - acc;
    }
    public long ExecInv(long acc)
    {
        return X - acc;
    }
}

public class Condition
{
    public char Cond = '.';
    public long CondVal = 0;

    public Condition(char cond, long condVal)
    {
        Cond = cond;
        CondVal = condVal;
    }
    public bool Eval(long value)
    {
        if (Cond == '.')
            return true;

        if (Cond == '<')
        {
            return (value < CondVal);
        }
        else if (Cond == '>')
        {
            return (value > CondVal);
        }
        throw new Exception();
    }
}