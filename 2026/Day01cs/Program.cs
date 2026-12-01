using System.Diagnostics;

namespace Day01cs;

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
        Dictionary<long, Histogram> dict = new();
        foreach (string line in inputCol)
        {
            long number = long.Parse(line);
            if (!dict.ContainsKey(number))
                dict.Add(number, new Histogram(number,0));

            dict[number].Count++;
        }
        List<Histogram> histo = dict.Values.ToList();
        histo.Sort((x, y) => y.Count.CompareTo(x.Count));

        long retVal = 1;
        foreach (Histogram h in histo.Take(3))
        {
            retVal *= h.Value;
        }

        return retVal.ToString();
    }
    private static string GetResult2(List<string> inputCol)
    {
        Dictionary<long, Histogram> dict = new();
        foreach (string line in inputCol)
        {
            long number = long.Parse(line);
            if (!dict.ContainsKey(number))
                dict.Add(number, new Histogram(number, 0));

            dict[number].Count++;
        }
        List<Histogram> histo = dict.Values.ToList();
        histo.Sort((x, y) => x.Count.CompareTo(y.Count));

        long retVal = 1;
        foreach (Histogram h in histo.Take(3))
        {
            retVal *= h.Value;
        }

        return retVal.ToString();
    }
}

public class Histogram
{
    public long Value { get; set; }
    public long Count { get; set; }

    public Histogram(long value = 0, long count = 0)
    {
        Value = value;
        Count = count;
    }
}
