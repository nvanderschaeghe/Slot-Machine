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
            Console.WriteLine("How much money do you want to start with?");
            int startBalance = Convert.ToInt32(Console.ReadLine());
            Boolean chosenModeIsValid = false;
            while (chosenModeIsValid == false)
            {
            Console.WriteLine($"What mode do you want to play?\n Press 1 for centerline only\n Press 2 for all horizontal lines\n Press 3 for all vertical lines\n Press 4 for the diagonals");
            int chosenModeByPlayer = Convert.ToInt32(Console.ReadLine());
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
    }
}
