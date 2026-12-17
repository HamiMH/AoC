using System.Diagnostics;
namespace Day09_LP;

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

        return "";
    }
    private static string GetResult2(List<string> inputCol)
    {
        return "";
    }


}

internal class Grid
{
    int Xsize;
    int Ysize;
    public char[,] Map;
    public Grid(List<string> inputCol)
    {
        int n = inputCol.Count;
        int m = inputCol[0].Length;

        Xsize = m + 2;
        Ysize = n + 2;
        Map = new char[Xsize, Ysize];

        for (int i = 0; i < Xsize; i++)
            for (int j = 0; j < Ysize; j++)
                if (i == 0 || j == 0 || i == Xsize - 1 || j == Ysize - 1)
                    Map[i, j] = '#';
                else
                    Map[i, j] = inputCol[j - 1][i - 1];
    }

    public long TotalCost()
    {
        LpSolve lp = LpSolve.make_lp(0, Xsize*Ysize-1);
        double[] c = new double[Xsize * Ysize];
        for (int i = 1; i < Xsize * Ysize; i++) c[i] = 1;
        lp.set_obj_fn(c);
        lp.set_minim();

        int lineNuber = 1;
        for (int x = 0; x < Xsize; x++)
        {
            for (int y = 0; y < Ysize; y++)
            {
                if (x == 0 && y == 0) continue;
                (int[] coefs, int rightVal) = CalculateEquationForNode(x, y);

                lp.add_constraint(coefs, lpsolve_constr_types.EQ, rightVal);
                lp.set_int(lineNuber, true);
                lineNuber++;
            }
        }
        var solved = lp.solve().ToString();
        if (solved != "OPTIMAL")
            throw new Exception();

        double[] vars = new double[Xsize * Ysize - 1];
        lp.get_variables(vars);
    }

    public char CalculateEquationForNode(int x, int y, int[]solutions)
    {
        int totalIndexSize = Xsize * Ysize * 2;
        int[] coefArr = new int[totalIndexSize];
        int rightSide;
        (int up, int left, int down, int right) = GetEdgeIndexes(x, y);

        if (coefArr[left] == 1 && coefArr[right] == 1)
            return '-';
        else if (coefArr[up] == 1 && coefArr[down] == 1)
            return '|';
        else if (coefArr[up] == 1 && coefArr[left] == 1)
            return 'J';
        else if (coefArr[up] == 1 && coefArr[right] == 1)
            return 'L';
        else if (coefArr[down] == 1 && coefArr[left] == 1)
            return '7';
        else if (coefArr[down] == 1 && coefArr[right] == 1)
            return 'F';
        else if (coefArr[up] == 0 && coefArr[down] == 0 && coefArr[left] == 0 && coefArr[right] == 0)
            return '.';
        else
            throw new Exception();
    }

    public (int, int, int, int) GetEdgeIndexes(int x, int y)
    {
        return (GetNodeIndex(x, y) * 2, GetNodeIndex(x, y) * 2 + 1, GetNodeIndex(x, y + 1) * 2, GetNodeIndex(x + 1, y) * 2 + 1);
    }

    public int GetNodeIndex(int x, int y)
    {
        return x + y * Xsize;
    }
}