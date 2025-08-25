using System;

class Program
    {
    static void Main()
    
        {
            Console.WriteLine("Chào mừng đến với game Sudoku!");
            Console.WriteLine("Mời bạn lựa chọn cấp độ: ");
            Console.WriteLine("1. Dễ");
            Console.WriteLine("2. Trung Bình");
            Console.WriteLine("3. Khó");
            int Level = 1;
            int removeCount = 40;
            try
            {
                Level = Convert.ToInt32(Console.ReadLine());
                switch (Level)
                {
                    case 1:
                        removeCount = 40;
                        break;
                    case 2:
                        removeCount = 50;
                        break;
                    case 3:
                        removeCount = 60;
                        break;
                    default:
                        Console.WriteLine("Lua chon khong hop le");
                        removeCount = 50;
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Lua chon khong hop le");
                removeCount = 50;
            }
        
    
            SudokuBoard game = new SudokuBoard();  
            game.Start(removeCount);
            game.Play();
        }
    }
