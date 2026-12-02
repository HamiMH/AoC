using System.Diagnostics;

namespace Day02cs;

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

    private static Dictionary<char, long> cols = new Dictionary<char, long>()
    { { 'r',0},{ 'o',1},{ 'y',2},{ 'g',3},{ 'b',4},{ 'v',5}, };



    private static string GetResult1(List<string> inputCol)
    {   
        long currPos = 0;
        long n=cols.Count;
        long retVal = 0;
        foreach (char c in inputCol[0])
        {
            long nextPos = cols[c];
            if(nextPos <= currPos)
                nextPos += n;
            retVal += nextPos - currPos;
            currPos = nextPos % n;
        }

        return retVal.ToString();
    }
    private static string GetResult2(List<string> inputCol)
    {
        long n = cols.Count;
        string line = inputCol[0];
        Dictionary<long, long> hist = new();
        foreach (char c in inputCol[0])
        {
            long val = cols[c];
            if (!hist.ContainsKey(val))
                hist.Add(val, 0);
            hist[val]++;
        }
        long retVal = 0;
        long lastExist = 0;

        long[] arr = { 0, 5, 4, 3, 2, 1 };
        foreach(long i in arr)
        {
            if (!hist.ContainsKey(i))
                continue;
            if (lastExist == i)
                retVal += 6;
            else if (i >lastExist )
                retVal += (i - lastExist);
            else
                retVal += n - (lastExist - i);
            lastExist = i;

            retVal += (hist[i] - 1)*n;
        }
        return retVal.ToString();
    }
}


