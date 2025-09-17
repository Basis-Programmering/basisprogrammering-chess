namespace basisprogrammering_chess
{
    internal class Program
    {
        enum Piece
        {
            Empty = 0,

            // White
            WP, WN, WB, WR, WQ, WK,

            // Black
            BP, BN, BB, BR, BQ, BK
        }
        static Piece[,] board = new Piece[8, 8];

        static void Main(string[] args)
        {
            SetupStartingPosition(board);
            PrintBoard(board);

            PlayLoop();

            Console.WriteLine("\nPress any key to exit.");
            Console.ReadLine();
        }
        static void PlayLoop()
        {
            Console.WriteLine("Commands: m=move, p=print, q=quit");

            while (true)
            {
                Console.Write("\n[m/p/q]: ");
                string cmd = Console.ReadLine();

                if (cmd == "q")
                {
                    break;
                }
                else if (cmd == "p")
                {
                    PrintBoard(board);
                    continue;
                }
                else if (cmd == "m")
                {
                    int rows = board.GetLength(0);
                    int cols = board.GetLength(1);

                    
                    int fromCol = ReadIndex($"From col (0..{cols - 1}): ", 0, cols - 1);
                    int fromRow = ReadIndex($"From row (0..{rows - 1}): ", 0, rows - 1);

                    Piece piece = board[fromRow, fromCol];
                    if (piece == Piece.Empty)
                    {
                        Console.WriteLine("No piece at source.");
                        continue;
                    }

                    // Destination

                    int toCol = ReadIndex($"To col (0..{cols - 1}): ", 0, cols - 1);
                    int toRow = ReadIndex($"To row (0..{rows - 1}): ", 0, rows - 1);

                    // Move Remember board is drawn "upside down"
                    board[toRow, toCol] = piece;
                    board[fromRow, fromCol] = Piece.Empty;

                    Console.WriteLine($"Moved piece {piece} from ({fromRow},{toRow}) to ({toRow}, {toCol})" );
                    PrintBoard(board);
                }
                else
                {
                    Console.WriteLine("Unknown command. Use m/p/q.");
                }
            }

            Console.WriteLine("Exiting…");

        }
        static int ReadIndex(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int v) && v >= min && v <= max)
                    return v;

                Console.WriteLine("Invalid index!");
            }
        }
        static void SetupStartingPosition(Piece[,] b)
        {
            // Black oficer pieces in the upper row
            b[7, 0] = Piece.BR;
            b[7, 1] = Piece.BN;
            b[7, 2] = Piece.BB;
            b[7, 3] = Piece.BQ;
            b[7, 4] = Piece.BK;
            b[7, 5] = Piece.BB;
            b[7, 6] = Piece.BN;
            b[7, 7] = Piece.BR;

            // Black pawns
            for (int c = 0; c < 8; c++)
                b[6, c] = Piece.BP;

            // White pawns
            for (int c = 0; c < 8; c++)
                b[1, c] = Piece.WP;

            // White oficer pieces in the Lower row
            b[0, 0] = Piece.WR;
            b[0, 1] = Piece.WN;
            b[0, 2] = Piece.WB;
            b[0, 3] = Piece.WQ;
            b[0, 4] = Piece.WK;
            b[0, 5] = Piece.WB;
            b[0, 6] = Piece.WN;
            b[0, 7] = Piece.WR;
        }

        static void PrintBoard(Piece[,] b)
        {
            // draw "upside down"
            for (int row = 7; row >= 0; row--)
            {
                Console.Write($"{row + 1} "); // Row label

                for (int col = 0; col < 8; col++)
                {
                    if ((col + row) % 2 == 1) // black background for uneven, white for even.
                    {
                        Console.BackgroundColor = ConsoleColor.White;
                        Console.ForegroundColor = ConsoleColor.Black;
                    }
                    Piece piece = b[row, col];
                    if (piece == Piece.Empty)
                    {
                        Console.Write("  ");
                    }
                    else
                    {
                        Console.Write(piece);
                    }
                    Console.ResetColor();
                }
                Console.WriteLine();
            }
            Console.WriteLine("  a b c d e f g h"); // column labels
        }
    }
}
