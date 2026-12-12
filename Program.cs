namespace Tic_Tac_To
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rng = new Random();



            bool gameWon = false;
            bool gameTie = false;
            bool borderOrGrid;
            int[,] rowsAndCollumsPlayer0 = new int[2, Constants.GRID_SIZE];
            int[,] rowsAndCollumsPlayerX = new int[2, Constants.GRID_SIZE];
            string[,] grid = new string[Constants.GRID_SIZE, Constants.GRID_SIZE];
            string[,] gridBorder = new string[Constants.GRID_SIZE * 4 + 1, Constants.GRID_SIZE * 2 + 1];
            grid = Logic.InitializeGrid(grid, Constants.GRID_SIZE);
            gridBorder = Logic.ConstructGridBorder(gridBorder, Constants.GRID_SIZE);
            while (!gameWon && !gameTie)
            {
                for (int i = 0; i < Constants.GRID_SIZE * 2 + 1; i++)
                {
                    for (int j = 0; j < Constants.GRID_SIZE * 4 + 1; j++)
                    {
                        borderOrGrid = Logic.CheckCoordinates(j, i);
                        if (borderOrGrid)
                        {
                            UIMethods.Write($"{grid[(j - 2) / 4, (i - 1) / 2]}");
                        }
                        else
                        {
                            UIMethods.Write($"{gridBorder[j, i]}");
                        }
                        //UIMethods.Write($"{gridBorder[j, i]}");
                    }
                    UIMethods.Write("\n");
                }
                int userInputCollum = 0;
                int userInputRow = 0;
                bool emptyCell = false;
                while (!emptyCell)
                {
                    UIMethods.Write($"To place your symbol first choose a row. (1/.../{Constants.GRID_SIZE})\n");
                    userInputCollum = UIMethods.GetCoordinateInput(Constants.GRID_SIZE);
                    UIMethods.Write($"To place your symbol first choose a collum. (1/.../{Constants.GRID_SIZE})\n");
                    userInputRow = UIMethods.GetCoordinateInput(Constants.GRID_SIZE);
                    emptyCell = Logic.CheckCellContent(grid, userInputRow, userInputCollum);
                    if (!emptyCell)
                    {
                        UIMethods.Write($"In this cell was a symbol placed already. Choose a different cell.\n");
                    }
                }
                grid[userInputRow, userInputCollum] = Constants.PLAYER_X_SYMBOL;
                gameWon = Logic.CheckForWinningLines(grid, userInputRow, userInputCollum, Constants.GRID_SIZE);
                if (gameWon)
                {
                    UIMethods.Write("You have a winning line.");
                    UIMethods.Write("\n");
                    break;
                }
                emptyCell = false;
                int randomCollum = 0;
                int randomRow = 0;
                while (!emptyCell)
                {
                    randomCollum = Logic.GenerateRAndomNumber(Constants.GRID_SIZE);
                    randomRow = Logic.GenerateRAndomNumber(Constants.GRID_SIZE);
                    emptyCell = Logic.CheckCellContent(grid, randomRow, randomCollum);
                }
                grid[randomRow, randomCollum] = Constants.PLAYER_0_SYMBOL;
                gameWon = Logic.CheckForWinningLines(grid, randomRow, randomCollum, Constants.GRID_SIZE);
                if (gameWon)
                {
                    UIMethods.Write("Your opponent has a winning line so you have lost unfortunately.");
                    break;
                }
                rowsAndCollumsPlayerX = Logic.AddMissingRowsAndLines(rowsAndCollumsPlayerX, userInputRow, userInputCollum);
                rowsAndCollumsPlayer0 = Logic.AddMissingRowsAndLines(rowsAndCollumsPlayer0, randomRow, randomCollum);
                gameTie = Logic.CheckForTie(rowsAndCollumsPlayerX, rowsAndCollumsPlayer0, Constants.GRID_SIZE);
                if (!gameTie)
                {
                    UIMethods.Write($"{gameWon} | {gameTie}");
                    UIMethods.Write("\n");
                }
            }
        }
    }
}