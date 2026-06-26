
using ExpenseTracker;
using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

Console.WriteLine("MyBudget Expense Tracker");

Console.WriteLine("=====================================================================");
int selected = 0;
decimal budget = 0;
int totalExpenses = 0;
decimal totalSpent = 0;
decimal averageSpent = 0;
decimal highestSpent = 0;
decimal foodTotals = 0;
decimal transportTotals = 0;
decimal utilitiesTotals = 0;
decimal entertainmentTotals = 0;
decimal othersTotals = 0;
try
{
    while (selected != 4)
    {
        while (true)
        {
            Console.WriteLine("1) Add an expense  2) View summary    3) Set monthly budget  4) Exit");
            Console.Write("> ");
            string choice = Console.ReadLine();
            if (int.TryParse(choice, out int value) && value is >= 1 and <= 4)
            {
                selected = value;
                break;
            }
            else
            {
                Console.WriteLine("value is invalid, Try Again");
            }
        }
        switch (selected)
        {
            case 1:

                DateOnly date;
                decimal amountPlanned = 0;
                string category;

                if (budget <= 0)
                {
                    Console.WriteLine("Please set a monthly budget first.");
                    break;
                }

                while (true)
                {
                    Console.Write("Description: ");
                    string description = Console.ReadLine();
                    if (!description.IsWhiteSpace())
                    {
                        break;
                    }
                }

                while (true)
                {
                    Console.Write("Amount: ");
                    string amount = Console.ReadLine();
                    if (decimal.TryParse(amount, out decimal value) && value is > 0)
                    {
                        amountPlanned = BudgetRules.ValidateAmount(value);

                        if (budget - totalSpent >= amountPlanned)
                        {
                            totalExpenses++;
                            totalSpent += amountPlanned;
                            if (amountPlanned > highestSpent)
                            {
                                highestSpent = amountPlanned;
                            }
                            averageSpent = totalSpent / totalExpenses;
                        }
                        else
                        {
                            Console.WriteLine("Amount exceeds budgeted balance remaining");
                            break;
                        }

                        break;
                    }
                    else
                    {
                        Console.WriteLine("Amount must be greater than 0, Try again");
                    }
                }

                while (true)
                {
                    Console.Write("Category: [Food/Transport/Utilities/Entertainment/Other] ");
                    category = BudgetRules.NormalizeCategory(Console.ReadLine());
                    if (category == null)
                    {
                        Console.WriteLine("invalid value, try again");
                    }
                    else
                    {
                        _ = category switch
                        {
                            "Food" => foodTotals += amountPlanned,
                            "Transport" => transportTotals += amountPlanned,
                            "Utilities" => utilitiesTotals += amountPlanned,
                            "Entertainment" => entertainmentTotals += amountPlanned,
                            "Other" => othersTotals += amountPlanned
                        };
                        break;
                    }
                    
                }

                while (true)
                {
                    Console.WriteLine("Date (blank = today): ");
                    string initialDate = Console.ReadLine();
                    if (initialDate == "")
                    {
                        date = DateOnly.FromDateTime(DateTime.Now);
                        break;
                    }
                    ;
                    if (DateOnly.TryParse(initialDate, out DateOnly correctdate) && correctdate < DateOnly.FromDateTime(DateTime.Now))
                    {
                        date = correctdate;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Date, Try again");
                    }
                }
                Console.Write("Notes(optional): ");
                string? notes = Console.ReadLine();

                Console.WriteLine($"  Recorded: {BudgetRules.FormatCurrency(amountPlanned)} | {category} | {date}");
                Console.WriteLine($"     Size band: {BudgetRules.ClassifyAmount(amountPlanned)}");
                Console.WriteLine($"  Budget:  {BudgetRules.FormatCurrency(budget - totalSpent)} remaining of {BudgetRules.FormatCurrency(budget)} -> {BudgetRules.BudgetStatus(budget - totalSpent, budget)}");
                break;




            case 2:

                if (totalExpenses < 1)
                {
                    Console.WriteLine("No Expense Recorded Yet");
                }
                else
                {
                    Console.WriteLine($" Number Of Expenses: {totalExpenses}");
                    Console.WriteLine($" Total Amount Spent: {totalSpent}");
                    Console.WriteLine($" Average of Expenses: {averageSpent}");
                    Console.WriteLine($" Highest Expense: {highestSpent}");
                    Console.WriteLine($"Food Totals: {foodTotals}");
                    Console.WriteLine($"Transport Totals: {transportTotals}");
                    Console.WriteLine($"Utilities Totals: {utilitiesTotals}");
                    Console.WriteLine($"Entertainment Totals {othersTotals}");
                    Console.WriteLine($"  Budget:  {BudgetRules.FormatCurrency(budget - totalSpent)} remaining of {BudgetRules.FormatCurrency(budget)} -> {BudgetRules.BudgetStatus(budget - totalSpent, budget)}");
                }
                
                break;


            case 3:


                bool gooddata = false;
                while (!gooddata)
                {
                    Console.Write("Monthly budget: ");
                    string amount = Console.ReadLine();
                    if (decimal.TryParse(amount, out decimal value) && value <= BudgetRules.MaxAmount)
                    {
                        budget = BudgetRules.ValidateAmount(value);
                        gooddata = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid Data, Try Again");
                    }
                }
                Console.WriteLine($"Budget set to {BudgetRules.FormatCurrency(budget)}");
                Console.WriteLine($"  Budget:  {BudgetRules.FormatCurrency(budget - totalSpent)} remaining of {BudgetRules.FormatCurrency(budget)} -> {BudgetRules.BudgetStatus(budget - totalSpent, budget)}");
                break;


            case 4:
                Console.WriteLine("Goodbye!");
                break;


        }

    }
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}



