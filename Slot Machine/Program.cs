using System.Net.Sockets;

namespace Slot_Machine
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int MODE_CENTER_LINE = 1;
            const int MODE_ALL_HORIZONTAL_LINES = 2;
            const int MODE_ALL_VERTICAL_LINES = 3;
            const int MODE_DIAGONALS = 4;
            const int MODE_CENTER_LINE_COST = 1;
            const int MODE_ALL_HORIZONTAL_COST = 3;
            const int MODE_ALL_VERTICAL_COST = 3;
            const int MODE_DIAGONALS_COST = 2;
            const int NO_MODE_CHOSEN = 0;
            const int ARRAY_ROWS = 3;
            const int ARRAY_COLUMS = 3;
            const int ROW_INDEX_ZERO = 0;
            const int COLUMN_INDEX_ZERO = 0;
            const int RANDOM_MINIMUM_NUMBER = 1;
            const int RANDOM_MAXIMIM_NUMBER = 5;
            const int ROWS_OFFSET = 1;
            Console.WriteLine("How much money do you want to start with?");
            int startBalance = Convert.ToInt32(Console.ReadLine());
            int[,] array2D = new int[ARRAY_ROWS, ARRAY_COLUMS];
            int rowIndex = ROW_INDEX_ZERO;
            int columnIndex = COLUMN_INDEX_ZERO;
            Boolean chosenModeIsValid = false;
            Boolean UserWantsToProceed = true;
            int chosenModeByPlayer = NO_MODE_CHOSEN;
            while (UserWantsToProceed = true)
            {


                while (chosenModeIsValid == false)
                {
                    Console.WriteLine($"What mode do you want to play?\n Press 1 for centerline only\n Press 2 for all horizontal lines\n Press 3 for all vertical lines\n Press 4 for the diagonals");
                    chosenModeByPlayer = Convert.ToInt32(Console.ReadLine());
                    if (chosenModeByPlayer == MODE_CENTER_LINE || chosenModeByPlayer == MODE_ALL_HORIZONTAL_LINES || chosenModeByPlayer == MODE_ALL_VERTICAL_LINES || chosenModeByPlayer == MODE_DIAGONALS)
                    {
                        chosenModeIsValid = true;
                    }
                    else
                    {
                        chosenModeIsValid = false;
                        Console.WriteLine($"{chosenModeByPlayer} is not a valid option");
                    }
                }

                //Generate random numbers in Array 
                while (rowIndex <= ARRAY_ROWS - ROWS_OFFSET)
                {
                    Random random = new Random();
                    int generatedNumber = random.Next(RANDOM_MINIMUM_NUMBER, RANDOM_MAXIMIM_NUMBER);
                    array2D[rowIndex, columnIndex] = generatedNumber;
                    columnIndex += 1;
                    if (columnIndex == ARRAY_COLUMS)
                    {
                        rowIndex += 1;
                        columnIndex = COLUMN_INDEX_ZERO;
                    }
                }
                //Print array to Screen
                rowIndex = ROW_INDEX_ZERO;
                columnIndex = COLUMN_INDEX_ZERO;
                while (rowIndex <= ARRAY_ROWS - ROWS_OFFSET)
                {
                    Console.Write($"{array2D[rowIndex, columnIndex]}\t");
                    columnIndex++;
                    if (columnIndex == ARRAY_COLUMS)
                    {
                        rowIndex++;
                        columnIndex = COLUMN_INDEX_ZERO;
                        Console.WriteLine();
                    }

                }
                //mode MODE_CENTER_LINE
            }

        }
    }
}
