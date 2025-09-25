/*  THis application allows for the user to open one of two menus.
    one for withdrawing money, one for depositing money into an account
 */

void BuildBankingApp() {
   
int menu = 0;
double funds = 100;

    while (menu != -1)
    {
        //main menu
        if (menu == 0)
        {
            Console.WriteLine("Welcome. To deposit funds enter 1. To withdraw enter 2. To exit enter -1");
            menu = Convert.ToInt16(Console.ReadLine());
        }
        //deposit
        else if (menu == 1)
        {
            Console.WriteLine("enter desired amount to be deposited. (Current balance: " + funds + ")");
            funds += Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("New balance: " + funds);
            menu = 0;
        }
        //withdraw
        else if (menu == 2)
        {
            Console.WriteLine("enter desired amount to be withdrawn. (Current balance: " + funds + ")");
            funds -= Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("New balance: " + funds);
            menu = 0;
        }
        //if anything else is selected, return to main menu
        else
        {
            Console.WriteLine("Invalid selection");
            menu = 0;
        }

    }
}

BuildBankingApp();