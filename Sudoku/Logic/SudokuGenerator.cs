namespace SudokuProject.Logic
{
    public static class SudokuGenerator
    {
        public static int[,] GeneratePuzzle()
        {
            int[,] puzzle = SudokuSolver.Solve(Empty());
            RemoveRandom(puzzle, 40);
            return puzzle;
        }

        private static int[,] Empty()
        {
            return new int[9, 9];
        }

        private static void RemoveRandom(int[,] board, int count)
        {
            Random rnd = new();
            for (int i = 0; i < count; i++)
            {
                int r = rnd.Next(9);
                int c = rnd.Next(9);
                board[r, c] = 0;
            }
        }
    }
}
