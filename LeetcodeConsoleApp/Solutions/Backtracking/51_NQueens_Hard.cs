namespace LeetcodeConsoleApp.Solutions.Backtracking;

public class NQueensSolution : ISolution<int, IList<IList<string>>>, ISolution
{
    public IList<IList<string>> Solve(int n)
    {
        var result = new List<IList<string>>();
        var board = new char[n][];
        for (var i = 0; i < n; i++)
        {
            var row = new char[n];
            for (var j = 0; j < row.Length; j++)
            {
                row[j] = '.';
            }
            board[i] = row;
        }

        Find(board, 0, result);
        return result;
    }

    private static void Find(char[][] board, int col, List<IList<string>> result)
    {
        if (col == board.Length)
        {
            var list = new List<string>();
            foreach (var line in board)
            {
                list.Add(new string(line.ToArray()));
            }
            result.Add(list);
        }

        for (var row = 0; row < board.Length; row++)
        {
            //check if it is safe to choose
            if (IsSafeToPlaceQueen(board, col, row))
            {
                board[col][row] = 'Q';
                Find(board, col + 1, result);
                board[col][row] = '.';
            }
        }
    }

    private static bool IsSafeToPlaceQueen(char[][] board, int col, int row)
    {
        // check other cells of the same row
        for (var column = 0; column < col; column++)
        {
            if (board[column][row] == 'Q')
            {
                return false;
            }
        }

        // upper diagonal
        for (int r = row - 1, c = col - 1; r >= 0 && c >= 0; r--, c--)
        {
            if (board[c][r] == 'Q')
            {
                return false;
            }
        }

        // lover diagonal
        for (int r = row + 1, c = col - 1; r < board[col].Length && c >= 0; r++, c--)
        {
            if (board[c][r] == 'Q')
            {
                return false;
            }
        }

        return true;
    }

    public void Run()
    {
        int[] inputs = [4];
        foreach (var input in inputs)
        {
            var result = Solve(input);
            
            foreach (var line in result)
            {
                foreach (var cell in line)
                {
                    Console.WriteLine(string.Join(" ", cell));
                }
                Console.WriteLine();
            }
        }
    }
}