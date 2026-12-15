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
            const int ROW_INDEX_ONE = 1;
            const int ROW_INDEX_TWO = 2;
            const int COLUMN_INDEX_ZERO = 0;
            const int COLUMN_INDEX_ONE = 1;
            const int COLUMN_INDEX_TWO = 2;
            const int RANDOM_MINIMUM_NUMBER = 1;
            const int RANDOM_MAXIMIM_NUMBER = 5;
            const int ROWS_OFFSET = 1;
            const int GET_LENGTH_ROWS = 0;
            const int REWARD_ONE_LINE = 4;
            const int OUT_OF_MONEY = 0;
            const int ZERO_LINES_WITH_EQUAL_NUMBERS = 0;
            const int ZERO_PROFIT = 0;
            const int DEVIDE_BY_TWO = 2;
            const string KEEP_PLAYING_INPUT = "yes";
            int startBalance = OUT_OF_MONEY;

            Boolean startBalanceConvertToIntResult = false;
            while (startBalanceConvertToIntResult == false)
            {
                Console.WriteLine("How much money do you want to start with?");
                string startBalanceRaw = Console.ReadLine();
                startBalanceConvertToIntResult = int.TryParse(startBalanceRaw, out startBalance);
                if (startBalanceConvertToIntResult == false)
                {
                    Console.WriteLine("This is not a valid number, please type in a number");
                }
            }


            int currentBalance = startBalance;
            int[,] array2D = new int[ARRAY_ROWS, ARRAY_COLUMS];
            int rowIndex = ROW_INDEX_ZERO;
            int columnIndex = COLUMN_INDEX_ZERO;
            int linesWithEqualNumbers = ZERO_LINES_WITH_EQUAL_NUMBERS;
            Boolean chosenModeIsValid = false;
            Boolean UserWantsToProceed = true;
            int chosenModeByPlayer = NO_MODE_CHOSEN;
            while (UserWantsToProceed == true)
            {
                linesWithEqualNumbers = ZERO_LINES_WITH_EQUAL_NUMBERS;
                int profitFromThisGame = ZERO_PROFIT;
                //Mode selection
                chosenModeIsValid = false;
                while (chosenModeIsValid == false)
                {

                    Console.WriteLine($"Hello player,what mode do you want to play?\n Press {MODE_CENTER_LINE} for centerline only\n Press {MODE_ALL_HORIZONTAL_LINES} for all horizontal lines\n Press {MODE_ALL_VERTICAL_LINES} for all vertical lines\n Press {MODE_DIAGONALS} for the diagonals");
                    string chosenModeByPlayerRaw = Console.ReadLine();
                    Boolean chosenModeByPlayerToIntResult = int.TryParse(chosenModeByPlayerRaw, out chosenModeByPlayer);
                    if (chosenModeByPlayerToIntResult == false)
                    {
                        Console.WriteLine("This is not a valid number, please type in a number");
                    }
                    if (chosenModeByPlayerToIntResult == true)
                    {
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

                }

                //Generate random numbers in Array 
                rowIndex = ROW_INDEX_ZERO;
                columnIndex = COLUMN_INDEX_ZERO;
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

                if (chosenModeByPlayer == MODE_CENTER_LINE)
                {
                    currentBalance -= MODE_CENTER_LINE_COST;
                    Boolean allCharactersAreEqual = false;
                    int rowCount = array2D.GetLength(GET_LENGTH_ROWS);
                    int centerRow = Math.Abs(rowCount / DEVIDE_BY_TWO);
                    for (columnIndex = COLUMN_INDEX_ONE; columnIndex < ARRAY_COLUMS; columnIndex++)
                    {
                        if (array2D[centerRow, COLUMN_INDEX_ZERO] == array2D[centerRow, columnIndex])
                        {
                            allCharactersAreEqual = true;
                        }
                        else
                        {
                            allCharactersAreEqual = false;
                            break;
                        }
                    }
                    if (allCharactersAreEqual == true)
                    {
                        Console.WriteLine($"Congratulations you won {REWARD_ONE_LINE} Euro");
                        currentBalance += REWARD_ONE_LINE;

                    }
                    if (allCharactersAreEqual == false)
                    {
                        Console.WriteLine($"no win this time, keep playing!");
                    }


                }
                //mode MODE_ALL_HORIZONTAL_LINE
                rowIndex = ROW_INDEX_ZERO;
                columnIndex = COLUMN_INDEX_ZERO;
                if (chosenModeByPlayer == MODE_ALL_HORIZONTAL_LINES)
                {
                    if (currentBalance < MODE_ALL_HORIZONTAL_COST)
                    {
                        Console.WriteLine($"Your balance is {currentBalance} Euro, this mode costs {MODE_ALL_HORIZONTAL_COST} Euro.\nyou don't have enough money to play this mode, please choose another mode. ");
                        UserWantsToProceed = true;
                    }
                    if (currentBalance >= MODE_ALL_HORIZONTAL_COST)
                    {
                        currentBalance -= MODE_ALL_HORIZONTAL_COST;
                        Boolean allCharactersAreEqual = false;
                        while (rowIndex < ARRAY_ROWS)
                        {
                            if (array2D[rowIndex, COLUMN_INDEX_ZERO] == array2D[rowIndex, columnIndex])
                            {
                                allCharactersAreEqual = true;
                                columnIndex++;
                                if (columnIndex == ARRAY_COLUMS)
                                {
                                    linesWithEqualNumbers++;
                                    rowIndex++;
                                    columnIndex = COLUMN_INDEX_ZERO;
                                }
                            }
                            else
                            {
                                allCharactersAreEqual = false;
                                rowIndex++;
                                columnIndex = COLUMN_INDEX_ZERO;
                            }

                        }
                        if (linesWithEqualNumbers != ZERO_LINES_WITH_EQUAL_NUMBERS)
                        {
                            profitFromThisGame = REWARD_ONE_LINE * linesWithEqualNumbers;
                            currentBalance += profitFromThisGame;
                            Console.WriteLine($"Congratulations, you won {profitFromThisGame} Euro!!");

                        }
                        else
                        {
                            Console.WriteLine("Unfortunately, no win this game, Keep Playing!!");

                        }

                    }
                }

                //mode MODE_VERTICAL_LINE
                rowIndex = ROW_INDEX_ZERO;
                columnIndex = COLUMN_INDEX_ZERO;
                if (chosenModeByPlayer == MODE_ALL_VERTICAL_LINES)
                {
                    if (currentBalance < MODE_ALL_VERTICAL_COST)
                    {
                        Console.WriteLine($"Your balance is {currentBalance} Euro, this mode costs {MODE_ALL_VERTICAL_COST} Euro.\nyou don't have enough money to play this mode, please choose another mode. ");
                        UserWantsToProceed = true;
                    }
                    if (currentBalance >= MODE_ALL_VERTICAL_COST)
                    {
                        currentBalance -= MODE_ALL_VERTICAL_COST;
                        Boolean allCharactersAreEqual = false;
                        while (columnIndex < ARRAY_COLUMS)
                        {
                            if (array2D[ROW_INDEX_ZERO, columnIndex] == array2D[rowIndex, columnIndex])
                            {
                                allCharactersAreEqual = true;
                                rowIndex++;
                                if (rowIndex == ARRAY_ROWS)
                                {
                                    linesWithEqualNumbers++;
                                    columnIndex++;
                                    rowIndex = ROW_INDEX_ZERO;
                                }
                            }
                            else
                            {
                                allCharactersAreEqual = false;
                                columnIndex++;
                                rowIndex = ROW_INDEX_ZERO;
                            }

                        }
                        if (linesWithEqualNumbers != ZERO_LINES_WITH_EQUAL_NUMBERS)
                        {
                            profitFromThisGame = REWARD_ONE_LINE * linesWithEqualNumbers;
                            currentBalance += profitFromThisGame;
                            Console.WriteLine($"Congratulations, you won {profitFromThisGame} Euro!!");

                        }
                        else
                        {
                            Console.WriteLine("Unfortunately, no win this game, Keep Playing!!");

                        }

                    }
                }
                //mode MODE_DIAGONALS
                rowIndex = ROW_INDEX_ZERO;
                columnIndex = COLUMN_INDEX_ZERO;
                if (chosenModeByPlayer == MODE_DIAGONALS)
                {
                    if (currentBalance < MODE_DIAGONALS_COST)
                    {
                        Console.WriteLine($"Your balance is {currentBalance} Euro, this mode costs {MODE_DIAGONALS_COST} Euro.\nyou don't have enough money to play this mode, please choose another mode. ");
                        UserWantsToProceed = true;
                    }
                    if (currentBalance >= MODE_DIAGONALS_COST)
                    {
                        currentBalance -= MODE_DIAGONALS_COST;
                        Boolean allCharactersAreEqual = false;
                        while (rowIndex < ARRAY_ROWS)
                        {
                            if (array2D[ROW_INDEX_ZERO, COLUMN_INDEX_ZERO] == array2D[rowIndex, columnIndex])
                            {
                                allCharactersAreEqual = true;
                                rowIndex++;
                                columnIndex++;

                            }
                            else
                            {
                                allCharactersAreEqual = false;
                                break;
                            }
                        }
                        if (allCharactersAreEqual == true)
                        {
                            linesWithEqualNumbers++;
                        }
                        rowIndex = ROW_INDEX_ZERO;
                        columnIndex = COLUMN_INDEX_TWO;
                        while (rowIndex < ARRAY_ROWS)
                        {
                            if (array2D[ROW_INDEX_ZERO, COLUMN_INDEX_TWO] == array2D[rowIndex, columnIndex])
                            {
                                allCharactersAreEqual = true;
                                rowIndex++;
                                columnIndex--;

                            }
                            else
                            {
                                allCharactersAreEqual = false;
                                break;
                            }
                        }
                        if (allCharactersAreEqual == true)
                        {
                            linesWithEqualNumbers++;
                        }
                        if (linesWithEqualNumbers != ZERO_LINES_WITH_EQUAL_NUMBERS)
                        {
                            profitFromThisGame = REWARD_ONE_LINE * linesWithEqualNumbers;
                            currentBalance += profitFromThisGame;
                            Console.WriteLine($"Congratulations, you won {profitFromThisGame} Euro!!");

                        }
                        else
                        {
                            Console.WriteLine("Unfortunately, no win this game, Keep Playing!!");

                        }

                    }

                }

                if (currentBalance <= OUT_OF_MONEY)
                {
                    Console.WriteLine("You don't have any balance left to continue playing\nThank you for playing!");
                    break;
                }
                if (currentBalance > OUT_OF_MONEY)
                {
                    Console.WriteLine($"Your balance is {currentBalance} Euro, do you want to proceed? Yes or No");
                    string UserWantsToProceedInput = Console.ReadLine();
                    if (UserWantsToProceedInput.ToLower() == KEEP_PLAYING_INPUT)
                    {
                        UserWantsToProceed = true;

                    }
                    else
                    {
                        break;
                    }
                }


            }
        }
    }
}


