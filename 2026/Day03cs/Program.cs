using System.Diagnostics;

namespace Day03cs;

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
        List<P> points = new List<P>();
        HashSet<P> pointsSet = new HashSet<P>();
        long retVat = 0;
        for (int y = 0; y < inputCol.Count; y++)
        {
            for (int x = 0; x < inputCol[y].Length; x++)
            {
                if (inputCol[y][x] == '#')
                {
                    P point = new P(x, y);
                    points.Add(point);
                    pointsSet.Add(point);
                }
            }
        }
        retVat = 0;
        for (int i = 0; i < points.Count; i++)
            for (int j = i + 1; j < points.Count; j++)
            {
                P p1 = points[i];
                P p2 = points[j];
                if (p2.X - p1.X != p2.Y - p1.Y)
                    continue;
                if (pointsSet.Contains(new P(p1.X, p2.Y)) && pointsSet.Contains(new P(p2.X, p1.Y)))
                    retVat++;
            }


        return retVat.ToString();
    }


    private static string GetResult2(List<string> inputCol)
    {
        List<P> points = new List<P>();
        HashSet<P> pointsSet = new HashSet<P>();
        long retVat = 0;
        for (int y = 0; y < inputCol.Count; y++)
        {
            for (int x = 0; x < inputCol[y].Length; x++)
            {
                if (inputCol[y][x] == '#')
                {
                    P point = new P(x, y);
                    points.Add(point);
                    pointsSet.Add(point);
                }
            }
        }
        retVat = 0;
        for (int i = 0; i < points.Count; i++)
            for (int j = i + 1; j < points.Count; j++)
            {
                P p1 = points[i];
                P p2 = points[j];
                (P p3, P p4)=GetOtherCorners(p1, p2);
                if (pointsSet.Contains(p3) && pointsSet.Contains(p4))
                    retVat++;
            }

        retVat /= 2;
        return retVat.ToString();
    }

    private static (P p3, P p4) GetOtherCorners(P p1, P p2)
    {
        double p1x = (double)p1.X;
        double p1y = (double)p1.Y;
        double p2x = (double)p2.X;
        double p2y = (double)p2.Y;
        double cx = (p1x + p2x) / 2.0;
        double cy = (p1y + p2y) / 2.0;
        double vx =p1x - cx;
        double vy = p1y - cy;
        double vx_90 = (vx * Math.Cos(Math.PI / 2.0)) - (vy * Math.Sin(Math.PI / 2.0));
        double vy_90 = (vx * Math.Sin(Math.PI / 2.0)) + (vy * Math.Cos(Math.PI / 2.0));
        double vx_270 = (vx * Math.Cos(3.0 * Math.PI / 2.0)) - (vy * Math.Sin(3.0 * Math.PI / 2.0));
        double vy_270 = (vx * Math.Sin(3.0 * Math.PI / 2.0)) + (vy * Math.Cos(3.0 * Math.PI / 2.0));

        double p3x = cx + vx_90;
        double p3y = cy + vy_90;
        double p4x = cx + vx_270;
        double p4y = cy + vy_270;


        P p3 = new P((long)Math.Round(p3x), (long)Math.Round(p3y));
        P p4 = new P((long)Math.Round(p4x), (long)Math.Round(p4y));

        if(Math.Abs(p3.X-p3x)> 0.1 || Math.Abs(p3.Y - p3y) > 0.1 || Math.Abs(p4.X - p4x) > 0.1 || Math.Abs(p4.Y - p4y) > 0.1)
            return (new P(-1, -1), new P(-1, -1));

        return (p3, p4);
    }
}


record P(long X, long Y);