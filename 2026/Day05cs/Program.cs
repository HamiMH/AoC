using System.Diagnostics;

namespace Day05cs;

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
        string[] butStrs = inputCol.First().Split(' ');
        List<Func<long, long>> funcs = butStrs.Select(ButToFunc).ToList();

        HashSet<long> results = new HashSet<long>();
        TryRecursive(funcs, 2, 0, results);

        return results.Sum().ToString();
    }

    private static void TryRecursive(List<Func<long, long>> funcs, long index, long val, HashSet<long> results)
    {
        if (index < 0)
            return;

        foreach (var func in funcs)
        {
            long newVal = func(val);
            if (newVal > 9999)
                return;
            results.Add(newVal);
            TryRecursive(funcs, index - 1, newVal, results);
        }
    }

    private static void TryRecursive2(List<Func<long, long>> funcs, long val, HashSet<long> results, HashSet<long> MEMO)
    {
        if(MEMO.Contains(val))
            return;
        MEMO.Add(val);
        foreach (var func in funcs)
        {
            long newVal = func(val);
            if (newVal > 9999)
                continue;
            results.Add(newVal);
            TryRecursive2(funcs,  newVal, results,MEMO);
        }
    }

    private static Func<long, long> ButToFunc(string but)
    {
        string str = but.Substring(1).Replace("]", "");

        if (char.IsDigit(str[0]) && str.Length==1)
            return x => x * 10 + (str[0] - '0');
        else if (str[0] == '*')
            return x => x * (str[1] - '0');
        else if (str[0] == '/')
            return x => x / (str[1] - '0');
        else if (str[1] == '-')
        {
            string from = str[0].ToString();
            string to = str[3].ToString();
            return x => long.Parse(x.ToString().Replace(from, to));
        }
        else if (str[0] == 'o')
            return x => long.Parse(Convert.ToString(x, 8));
        else if (str[0] == 'b')
            return x => x / 10;
        else
            throw new ArgumentException("Invalid button format");
    }

    private static string GetResult2(List<string> inputCol)
    {
        string[] butStrs = inputCol.First().Split(' ');
        List<Func<long, long>> funcs = butStrs.Select(ButToFunc).ToList();

        HashSet<long> results = new HashSet<long>();
        HashSet<long> MEMO = new HashSet<long>();
        TryRecursive2(funcs, 0, results, MEMO);
        return results.Sum().ToString();
    }
}