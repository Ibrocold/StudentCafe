//Ibrahim Akinkunmi Bello
//N01792288

using System;

string[] menuItems = new string[6];
double coffeePrice = 2.00;
double doughnutsPrice = 1.50;
double juicePrice = 2.50;
double potatoesPrice = 3.50;
double CroissantsPrice = 3.00;
double applesPrice = 1.00;

int chosen;
int itemcount;

int coffeequantity = 0;
int doughnutsquantity=0;
int juicequantity=0;
int potatoesquantity=0;
int croissantquantity=0;
int applesquantity=0;

double coffeesubtotal = 0;
double doughnutssubtotal = 0;
double juicesubtotal = 0;
double potatoesubtotal = 0;
double croissantsubtotal = 0;
double applessubtotal = 0;
bool checkout = false;
double cashavailablenow = 0;

Console.WriteLine($"Welcome To Our Cafe");
Console.WriteLine($"Select 1 for Coffee, Price {coffeePrice:C}");
Console.WriteLine($"Select 2 for Doughnuts, Price {doughnutsPrice:C}");
Console.WriteLine($"Select 3 for Juice, Price {juicePrice:C}");
Console.WriteLine($"Select 4 for Potatoes, Price {potatoesPrice:C}");
Console.WriteLine($"Select 5 for Apples, Price {applesPrice:C}");
Console.WriteLine($"Select 6 for Croissants, Price {CroissantsPrice:C}");
do
{

    while (true)
    {
        Console.Write("Food Choice: ");
        string foodChoice = Console.ReadLine();
        if (int.TryParse(foodChoice, out int choice))
        {
            chosen = choice;
            break;
        }

    }
    while (true)
    {
        Console.Write("Food Quantity: ");
        string foodQuantity = Console.ReadLine();
        if (int.TryParse(foodQuantity, out int amount) && (amount > 0 && amount <= 10))
        {
            itemcount = amount;
            break;
        }

    }
    
    Console.WriteLine("Checkout? Y for yes, N for No");
    
    string response = Console.ReadLine();

    if (response.Equals("Y")|| response.Equals("y"))
    {
        checkout = true;
    }

    if (chosen == 1)
    {
        menuItems[0] = "Coffee";
        coffeequantity += itemcount;
        coffeesubtotal = coffeequantity * coffeePrice;
    }
    if (chosen == 2)
    {
        menuItems[1] = "Doughnuts";
        doughnutsquantity += itemcount;
        doughnutssubtotal = doughnutsquantity * doughnutsPrice;
    }
    if (chosen == 3)
    {
        menuItems[2] = "Juice";
        juicequantity += itemcount;
        juicesubtotal = juicequantity * juicePrice;
    }
    if (chosen == 4)
    {
        menuItems[3] = "Potatoes";
        potatoesquantity += itemcount;
        potatoesubtotal = potatoesquantity * potatoesPrice;
    }
    if (chosen == 5)
    {
        menuItems[4] = "Apples";
        applesquantity += itemcount;
        applessubtotal = applesquantity * applesPrice;
    }
    if (chosen == 6)
    {
        menuItems[5] = "Croissants";
        croissantquantity += itemcount;
        croissantsubtotal = croissantquantity * CroissantsPrice;
    }
}
while (!checkout);


double finalSubtotal = applessubtotal + croissantsubtotal + potatoesubtotal + juicesubtotal + coffeesubtotal + doughnutssubtotal;

double totalPlusTax = 0;
double discount = 0;
if (finalSubtotal > 25)
{
    discount = 10;
    finalSubtotal = finalSubtotal - ((discount / 100) * finalSubtotal);
}
double tax = (0.13 * finalSubtotal);
totalPlusTax = finalSubtotal + tax;

Console.WriteLine("               ======================Receipt=====================");
Console.WriteLine("");
Console.WriteLine("              Item        Quantity              Price                    Subtotal");

foreach(string item in menuItems)
{
    if (!string.IsNullOrEmpty(item) && item.Equals("Apples"))
    {
        Console.WriteLine($"             Apple           {applesquantity}                    {applesPrice:C}                   {applessubtotal:C}");
    }

    if (!string.IsNullOrEmpty(item) && item.Equals("Coffee"))
    {
        Console.WriteLine($"             Coffee          {coffeequantity}                    {coffeePrice:C}                   {coffeesubtotal:C}");
    }
    if (!string.IsNullOrEmpty(item) && item.Equals("Croissants"))
    {
        Console.WriteLine($"             Croissants      {croissantquantity}                 {CroissantsPrice:C}               {croissantsubtotal:C}");
    }
    if (!string.IsNullOrEmpty(item) && item.Equals("Potatoes"))
    {  
        Console.WriteLine($"              Potatoes        {potatoesquantity}                 {potatoesPrice:C}                 {potatoesubtotal:C}");
    }
    if (!string.IsNullOrEmpty(item) && item.Equals("Juice"))
    {
        Console.WriteLine($"              Juice            {juicequantity}                   {juicePrice:C}                   {juicesubtotal:C}");
    }
    if (!string.IsNullOrEmpty(item) && item.Equals("Doughnuts"))
    {
        Console.WriteLine($"             Doughnuts        {doughnutsquantity}                 {doughnutsPrice:C}                  {doughnutssubtotal:C}");
    }
}
Console.WriteLine($"         Grand Subtotal                                                   {finalSubtotal:C}");
Console.WriteLine($"         HST TAX@ 13%                                                     {tax:C}");

Console.WriteLine($"         Discount                                                         {discount:C}");
Console.WriteLine($"         Total Amount Due                                                 {totalPlusTax:C}");
Console.WriteLine("");
while (true)
{
    Console.Write("How much are you paying? ");
    string cashavailable = Console.ReadLine();
    if(double.TryParse(cashavailable, out double value) && value >= totalPlusTax)
    {
        cashavailablenow = value;
        break;
    }
}
double change = cashavailablenow - totalPlusTax;

Console.WriteLine($"This is your change                                                      {change:C}");







