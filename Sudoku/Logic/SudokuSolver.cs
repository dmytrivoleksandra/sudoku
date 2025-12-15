namespace SudokuProject.Logic
{
    public static class SudokuSolver
    {
        public static int[,] Solve(int[,] board)
        {
            SolveBoard(board);
            return board;
        }

        private static bool SolveBoard(int[,] b)
        {
            for (int r = 0; r < 9; r++)
                for (int c = 0; c < 9; c++)
                    if (b[r, c] == 0)
                    {
                        for (int num = 1; num <= 9; num++)
                        {
                            if (IsValid(b, r, c, num))
                            {
                                b[r, c] = num;
                                if (SolveBoard(b)) return true;
                                b[r, c] = 0;
                            }
                        }
                        return false;
                    }
            return true;
        }

        private static bool IsValid(int[,] b, int row, int col, int num)
        {
            for (int x = 0; x < 9; x++)
                if (b[row, x] == num || b[x, col] == num)
                    return false;

            int br = row / 3 * 3;
            int bc = col / 3 * 3;

            for (int r = br; r < br + 3; r++)
                for (int c = bc; c < 3 + bc; c++)
                    if (b[r, c] == num)
                        return false;

            return true;
        }
    }
}
