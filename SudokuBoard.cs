using System;
using System.Linq;

class SudokuBoard : Game
{
    public int[,] Board { get; private set; }
    private int[,] Solution { get; set; }
    private Random rand = new Random();
    public SudokuBoard()
    {
        Solution = new int[9, 9]
    {
        { 1,8,5, 3,6,7, 4,2,9},
        { 9,6,2, 5,1,4, 3,7,8},
        { 3,7,4, 8,2,9, 5,6,1},
        { 8,2,7, 9,4,5, 6,1,3},
        { 5,3,1, 2,7,6, 9,8,4},
        { 6,4,9, 1,3,8, 2,5,7},
        { 2,1,8, 6,9,3, 7,4,5},
        { 4,9,6, 7,5,1, 8,3,2},
        { 7,5,3, 4,8,2, 1,9,6}
    };
        Board = (int[,])Solution.Clone();
    }
    public void Shuffle()
    {
    for (int group = 0; group < 3; group++)
    {
        int baseRow = group * 3;
        int row1 = baseRow + rand.Next(0, 3);
        int row2 = baseRow + rand.Next(0, 3);

        if (row1 != row2)
        {
            for (int col = 0; col < 9; col++)
            {
                int temp = Solution[row1, col];
                Solution[row1, col] = Solution[row2, col];
                Solution[row2, col] = temp;
            }
        }
    }

    for (int group = 0; group < 3; group++)
    {
        int baseCol = group * 3;
        int col1 = baseCol + rand.Next(0, 3);
        int col2 = baseCol + rand.Next(0, 3);

        if (col1 != col2)
        {
            for (int row = 0; row < 9; row++)
            {
                int temp = Solution[row, col1];
                Solution[row, col1] = Solution[row, col2];
                Solution[row, col2] = temp;
            }
        }
    }

    Board = (int[,])Solution.Clone();
    }

    public void RemoveNumbers(int count)
    {
        int removed = 0;
        while (removed < count)
        {
            int row = rand.Next(0, 9);
            int col = rand.Next(0, 9);
            if (Board[row, col] != 0)
            {
                Board[row, col] = 0;
                removed++;
            }
        }
    }
    public void PrintBoard()
    {
        for (int i = 0; i < 9; i++)
        {
            if (i % 3 == 0 && i != 0)
                Console.WriteLine("------+-------+------");
            for (int j = 0; j < 9; j++)
            {
                {
                    if (j % 3 == 0 && j != 0)

                        Console.Write("| ");
                    Console.Write(Board[i, j] == 0 ? ". " : Board[i, j] + " ");
                }
            }
            Console.WriteLine();
        }
    }
     public override void Start(int removeCount)
    {
        base.Start(removeCount);
        Shuffle();
        RemoveNumbers(removeCount);
    }

        public override void Play()
    {
        while (!IsCompleted)
        {
            Console.Clear();
            Console.WriteLine("Lượt chơi thứ: " + PlayCount);
            PrintBoard();

            try
            {

                Console.Write("Nhập hàng (1-9): ");
                int row = Convert.ToInt32(Console.ReadLine()) - 1;
                Console.Write("Nhập cột (1-9): ");
                int col = Convert.ToInt32(Console.ReadLine()) - 1;
                Console.Write("Nhập số (1-9): ");
                int num = Convert.ToInt32(Console.ReadLine());

                if (CheckBoard(row, col, num))
                {
                    Board[row, col] = num;
                    if (CheckCompleted())
                    {
                        IsCompleted = true;
                        Console.Clear();
                        PrintBoard();
                        Console.WriteLine("Chúc mừng! Bạn đã hoàn thành Sudoku!");
                        End();
                    }
                }
                else
                {
                    PlayCount++;
                    Console.WriteLine("Số không hợp lệ! Nhấn Enter để tiếp tục...");
                    Console.ReadLine();
                }
            }
            catch (FormatException)
            {
                PlayCount++;
                Console.WriteLine("Dữ liệu nhập không hợp lệ! Nhấn Enter để thử lại...");
                Console.ReadLine();
            }
        }
    }
    public bool CheckBoard(int row, int col, int num)
    {
        if (num < 1 || num > 9) return false;
        if (Board[row, col] != 0) return false;

        for (int i = 0; i < 9; i++)
            if (Board[row, i] == num || Board[i, col] == num)
                return false;

        int startRow = row / 3 * 3;
        int startCol = col / 3 * 3;
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (Board[startRow + i, startCol + j] == num)
                    return false;
        return true;
    }
    public bool CheckCompleted()
    {
        for (int i = 0; i < 9; i++)
            for (int j = 0; j < 9; j++)
                if (Board[i, j] == 0)
                    return false;
        return true;
    }
   
    
}