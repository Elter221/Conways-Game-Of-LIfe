namespace GameOfLife;

/// <summary>
/// Represents Conway's Game of Life in a parallel version.
/// The class provides methods to simulate the game's evolution based on simple rules.
/// </summary>
public sealed class GameOfLifeParallelVersion
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GameOfLifeParallelVersion"/> class with the specified number of rows and columns of the grid. The initial state of the grid is randomly set with alive or dead cells.
    /// </summary>
    /// <param name="rows">The number of rows in the grid.</param>
    /// <param name="columns">The number of columns in the grid.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the number of rows or columns is less than or equal to 0.</exception>
    public GameOfLifeParallelVersion(int rows, int columns)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(rows, 1);
        ArgumentOutOfRangeException.ThrowIfLessThan(columns, 1);
        this.Rows = rows;
        this.Columns = columns;
        this.Grid = new bool[rows, columns];
        _ = Parallel.For(0, rows, i =>
        {
            var cell = new Random();
            for (int j = 0; j < columns; j++)
            {
                this.Grid[i, j] = cell.Next(0, 2) == 1;
            }
        });

        this.GridInitial = (bool[,])this.Grid.Clone();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GameOfLifeParallelVersion"/> class with the given grid.
    /// </summary>
    /// <param name="grid">The 2D array representing the initial state of the grid.</param>
    /// <exception cref="ArgumentNullException">Thrown when the <param name="grid"/> is null.</exception>
    public GameOfLifeParallelVersion(bool[,] grid)
    {
        this.Grid = (bool[,])grid.Clone();
        this.GridInitial = (bool[,])grid.Clone();
    }

    public int Columns { get; set; }

    public int Rows { get; set; }

    public bool[,] Grid { get; set; }

    /// <summary>
    /// Gets the current generation grid as a separate copy.
    /// </summary>
    public bool[,] CurrentGeneration
    {
        get
        {
            var curr_grid = new bool[this.Grid.GetLength(0), this.Grid.GetLength(1)];
            _ = Parallel.For(0, this.Grid.GetLength(0), i =>
            {
                for (int j = 0; j < this.Grid.GetLength(1); j++)
                {
                    curr_grid[i, j] = this.Grid[i, j];
                }
            });

            return curr_grid;
        }
    }

    /// <summary>
    /// Gets the current generation number.
    /// </summary>
    public int Generation { get; private set; }

    private bool[,] GridInitial { get; }

    /// <summary>
    /// Restarts the game by resetting the current grid to the initial state.
    /// </summary>
    public void Restart()
    {
        this.Grid = (bool[,])this.GridInitial.Clone();
        this.Generation = 0;
    }

    /// <summary>
    /// Advances the game to the next generation based on the rules of Conway's Game of Life.
    /// </summary>
    public void NextGeneration()
    {
        var nextGen = (bool[,])this.Grid.Clone();

        _ = Parallel.For(0, this.Grid.GetLength(0), i =>
        {
            _ = Parallel.For(0, this.Grid.GetLength(1), j =>
            {
                int alive = this.CountAliveNeighbors(i, j);
                if (this.Grid[i, j])
                {
                    nextGen[i, j] = alive == 2 || alive == 3;
                }
                else
                {
                    nextGen[i, j] = alive == 3;
                }
            });
        });

        this.Generation++;
        this.Grid = nextGen;
    }

    /// <summary>
    /// Counts the number of alive neighbors for a given cell in the grid.
    /// </summary>
    /// <param name="row">The row index of the cell.</param>
    /// <param name="column">The column index of the cell.</param>
    /// <returns>The number of alive neighbors for the specified cell.</returns>
    private int CountAliveNeighbors(int row, int column)
    {
        int alive = 0;
        for (int i = -1; i <= 1; i++)
        {
            for (int j = -1; j <= 1; j++)
            {
                if (i == 0 && j == 0)
                {
                    continue;
                }

                int neighborRow = row + i;
                int neighborCol = column + j;

                if (neighborRow >= 0 && neighborRow < this.Grid.GetLength(0) &&
                    neighborCol >= 0 && neighborCol < this.Grid.GetLength(1) &&
                    this.Grid[neighborRow, neighborCol])
                {
                    alive++;
                }
            }
        }

        return alive;
    }
}
