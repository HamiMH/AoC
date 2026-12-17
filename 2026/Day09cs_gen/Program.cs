using System;
using System.Collections.Generic;
using System.Linq;

class AoC2026Day9Generator
{
    static readonly Random Rng = new Random(42); // Fixní seed pro reprodukovatelnost

static void Main()
{
    // Velikost musí být sudá (min. 6x6), např. 20x20 nebo 30x30
    int rows = 20;
    int cols = 20;
    double hideProbability = 0.65; // 65 % znaků se skryje jako '.'

    char[,] fullGrid = GenerateSingleLoopGrid(rows, cols);
    char[,] maskedGrid = MaskGrid(fullGrid, hideProbability);

    Console.WriteLine($"=== TEST INPUT ({rows}x{cols}) ===");
    PrintGrid(maskedGrid);

    Console.WriteLine("\n=== EXPECTED SOLUTION (FULL LOOP) ===");
    PrintGrid(fullGrid);
}

static char[,] GenerateSingleLoopGrid(int rows, int cols)
{
    if (rows % 2 != 0 || cols % 2 != 0)
        throw new ArgumentException("Rozměry musí být sudé.");

    int halfR = rows / 2;
    int halfC = cols / 2;

    // 1. Vygenerujeme náhodnou kostru (Spanning Tree) na poloviční mřížce
    bool[,] visited = new bool[halfR, halfC];
    // hrany mezi buňkami poloviční mřížky: rightEdge[r,c] a downEdge[r,c]
    bool[,] rightEdge = new bool[halfR, halfC];
    bool[,] downEdge = new bool[halfR, halfC];

    void Dfs(int r, int c)
    {
        visited[r, c] = true;
        var dirs = new (int dr, int dc)[] { (-1, 0), (1, 0), (0, -1), (0, 1) }
            .OrderBy(_ => Rng.Next()).ToArray();

        foreach (var (dr, dc) in dirs)
        {
            int nr = r + dr, nc = c + dc;
            if (nr >= 0 && nr < halfR && nc >= 0 && nc < halfC && !visited[nr, nc])
            {
                if (dr == 1) downEdge[r, c] = true;
                else if (dr == -1) downEdge[nr, nc] = true;
                else if (dc == 1) rightEdge[r, c] = true;
                else if (dc == -1) rightEdge[nr, nc] = true;

                Dfs(nr, nc);
            }
        }
    }

    Dfs(0, 0);

    // 2. Převedeme kostru na jeden velký cyklus v plné mřížce (2x2 bloky)
    // Každý uzel (hr, hc) odpovídá bloku (2*hr..2*hr+1, 2*hc..2*hc+1)
    bool[,] up = new bool[rows, cols];
    bool[,] down = new bool[rows, cols];
    bool[,] left = new bool[rows, cols];
    bool[,] right = new bool[rows, cols];

    void Connect(int r1, int c1, int r2, int c2)
    {
        if (r2 == r1 - 1) { up[r1, c1] = true; down[r2, c2] = true; }
        if (r2 == r1 + 1) { down[r1, c1] = true; up[r2, c2] = true; }
        if (c2 == c1 - 1) { left[r1, c1] = true; right[r2, c2] = true; }
        if (c2 == c1 + 1) { right[r1, c1] = true; left[r2, c2] = true; }
    }

    for (int hr = 0; hr < halfR; hr++)
    {
        for (int hc = 0; hc < halfC; hc++)
        {
            int r = hr * 2;
            int c = hc * 2;

            bool hasUp = hr > 0 && downEdge[hr - 1, hc];
            bool hasDown = downEdge[hr, hc];
            bool hasLeft = hc > 0 && rightEdge[hr, hc - 1];
            bool hasRight = rightEdge[hr, hc];

            // Vnitřní spoje 2x2 bloku (přerušujeme tam, kde vede hrana kostry ven)
            if (!hasUp) Connect(r, c, r, c + 1);
            if (!hasDown) Connect(r + 1, c, r + 1, c + 1);
            if (!hasLeft) Connect(r, c, r + 1, c);
            if (!hasRight) Connect(r, c + 1, r + 1, c + 1);

            // Spoje mezi sousedními 2x2 bloky
            if (hasRight)
            {
                Connect(r, c + 1, r, c + 2);
                Connect(r + 1, c + 1, r + 1, c + 2);
            }
            if (hasDown)
            {
                Connect(r + 1, c, r + 2, c);
                Connect(r + 1, c + 1, r + 2, c + 1);
            }
        }
    }

    // 3. Získáme výsledné znaky trubek
    char[,] grid = new char[rows, cols];
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            grid[r, c] = (up[r, c], down[r, c], left[r, c], right[r, c]) switch
            {
                (true, true, false, false) => '|',
                (false, false, true, true) => '-',
                (false, true, false, true) => 'F',
                (false, true, true, false) => '7',
                (true, false, false, true) => 'L',
                (true, false, true, false) => 'J',
                _ => '#'
            };
        }
    }

    return grid;
}

static char[,] MaskGrid(char[,] fullGrid, double hideProbability)
{
    int rows = fullGrid.GetLength(0);
    int cols = fullGrid.GetLength(1);
    char[,] result = new char[rows, cols];

    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            if (fullGrid[r, c] != '#' && Rng.NextDouble() < hideProbability)
                result[r, c] = '.';
            else
                result[r, c] = fullGrid[r, c];
        }
    }
    return result;
}

static void PrintGrid(char[,] grid)
{
    for (int r = 0; r < grid.GetLength(0); r++)
    {
        for (int c = 0; c < grid.GetLength(1); c++)
            Console.Write(grid[r, c]);
        Console.WriteLine();
    }
}
}