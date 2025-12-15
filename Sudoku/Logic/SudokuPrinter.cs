namespace SudokuProject.Logic
{
    public static class SudokuPrinter
    {
        public static void PrintBoard(int[,] board)
        {
            Console.Clear();
            Console.WriteLine("+-------+-------+-------+");

            for (int i = 0; i < 9; i++)
            {
                Console.Write("| ");
                for (int j = 0; j < 9; j++)
                {
                    Console.Write(board[i, j] == 0 ? ". " : board[i, j] + " ");
                    if ((j + 1) % 3 == 0) Console.Write("| ");
                }
                Console.WriteLine();

                if ((i + 1) % 3 == 0)
                    Console.WriteLine("+-------+-------+-------+");
            }
        }
    }
}
