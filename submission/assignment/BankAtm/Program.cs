string pin = "1234";
int attempts = 3;
bool accepted = false;
while (attempts > 0 && !accepted)
{
    Console.Write("Please enter PIN: ");
    string enteredPin = Console.ReadLine();
    if (enteredPin == pin) accepted = true;
    else
    {
        attempts--;
        Console.WriteLine("Wrong PIN! "+attempts+" attempts are left.");
    }
}
if (!accepted)
{
    Console.WriteLine("Access denied.");
    return;
}
Console.WriteLine("Access granted.");

decimal balance = 15000m;
bool running = true;
while (running)
{
    Console.WriteLine("ATM MENU:");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");
    string input = Console.ReadLine();
    int choice;
    bool isValid = int.TryParse(input, out choice);
    if (!isValid)
    {
        Console.WriteLine("Invalid choice!");
        continue;
    }
    switch (choice)
    {
        case 1:
            Console.WriteLine("Balance: "+ balance+" EGP");
            break;
        case 2:
            Console.WriteLine("Withdraw coming soon");
            break;
        case 3:
            Console.WriteLine("Deposit coming soon");
            break;
        case 4:
            running = false;
            Console.WriteLine("Thank you for using our ATM.");
            break;
        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}
