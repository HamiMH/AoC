using System.Diagnostics;
using System.Text;

namespace Day08cs;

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
        string seed = inputCol[0].Substring(6);
        long start = long.Parse( inputCol[1].Substring(16));
        long length = long.Parse(inputCol[2].Substring(17));

        List<char> arr = new List<char>();
        foreach (char c in seed)
            arr.Add(c);

        int step = 1;
        while (arr.Count < start + length)
        {
            int startIndex = step-1;
            for(int i =startIndex+step-1;i>= startIndex; i--)
            {
                arr.Add(arr[i]);
            }

            step++;
        }
        StringBuilder sb = new StringBuilder();
        for(int i = (int)start; i < start + length; i++)
            sb.Append(arr[i-1]);
        return sb.ToString();
    }

    private static string GetResult2(List<string> inputCol)
    {
        string seed = inputCol[0].Substring(6);
        long start = long.Parse(inputCol[1].Substring(16))-1;
        start += 100000000000000;
        long length = long.Parse(inputCol[2].Substring(17));

        List<char> arr = new List<char>();
        foreach (char c in seed)
            arr.Add(c);

        StringBuilder sb = new StringBuilder();
        for (long i = start; i < start + length; i++)
        {
            char c = GetCharAt(i, arr);
            sb.Append(c);
        }

        return sb.ToString();
    }

    private static char GetCharAt(long index, List<char> arr)
    {
        if(index<arr.Count)
            return arr[(int)index];

        int baseSize = arr.Count;
        long windStart = baseSize-1;
        long windEnd = baseSize-1;
        for (long windInd=1; ; windInd++)
        {
            windStart=windEnd + 1;
            windEnd = windStart + windInd - 1;
            if(index< windStart || index > windEnd)
                continue;

            long posFromEndWind = windEnd- index;

            return GetCharAt((windInd-1)+posFromEndWind, arr);
        }
        throw new NotImplementedException();
    }

}


