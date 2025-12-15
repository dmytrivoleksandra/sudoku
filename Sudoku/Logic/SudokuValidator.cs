namespace SudokuProject.Logic
{
    public static class SudokuValidator
    {
        public static bool IsSolved(int[,] board)
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (board[r, c] == 0)
                        return false;

            return true;
        }
    }
}
