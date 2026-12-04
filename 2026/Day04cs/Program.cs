using System.Diagnostics;

namespace Day04cs;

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
        long retVal = 0;
        foreach (string s in inputCol)
        {
            long rv= ResolveBarcode(s);
            //Console.WriteLine(rv);
            retVal += rv;
        }
        return retVal.ToString();
    }

    private static long ResolveBarcode(string s)
    {
        for (int i = 1; i <= s.Length; i++)
        {
            long[] arr = new long[i];
            bool valid = true;
            for (int j = 0; j < s.Length; j++)
            {
                long code = s[j] == '?' ? 0 : cols[s[j]] + 1;
                if (arr[j % i] == code || code ==0)
                    continue;
                else if (arr[j % i] == 0)
                    arr[j % i] = code;
                else
                {
                    valid = false;
                    break;
                }
            }
            if (valid)
                return i;
        }
        return s.Length;
    }

    private static string GetResult2(List<string> inputCol)
    {
        string joined = string.Concat(inputCol);
        long retVal = ResolveBarcode(joined);
        return retVal.ToString();
    }
}


