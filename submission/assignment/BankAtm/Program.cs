string pin = "1234";
int attempts = 3;
bool accepted = false;
while (attempts > 0 && !accepted)
{
    Console.Write("Please enter PIN: ");
    string? enteredPin = Console.ReadLine();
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

decimal basicBalance = 15000m;
decimal balance = basicBalance;
bool running = true;
int notes200 = 20;
int notes100 = 30;
decimal dailyWithdraw = 0m;
decimal sessionWithdraw = 0m;
decimal sessionDeposit = 0m;
while (running)
{
    Console.WriteLine("ATM MENU:");
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Enter your choice: ");
    string? input = Console.ReadLine();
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
            Console.WriteLine("Balance: " + balance.ToString("N2") + " EGP");
            break;
        case 2:
        {
            Console.Write("Enter amount to withdraw: ");
            string? amountIn = Console.ReadLine();
            decimal amount;
            bool valid = decimal.TryParse(amountIn, out amount);
            if (!valid)
            {
                Console.WriteLine("Invalid amount!");
                break;
            }
            if (amount < 100)
            {
                Console.WriteLine("Minimum withdrawal amount is 100 EGP.");
                break;
            }
            if (amount > 5000)
            {
                Console.WriteLine("Maximum withdrawal amount is 5000 EGP.");
                break;
            }
            if (amount%100!= 0)
            {
                Console.WriteLine("Amount must be a multiple of 100.");
                break;
            }
            if (amount> balance)
            {
                Console.WriteLine("Insufficient balance!");
                break;
            }
            if (amount>10000-dailyWithdraw)
            {
                Console.WriteLine("Daily withdrawal limit exceeded!");
                break;
            }
            int used200 = Math.Min((int)(amount / 200), notes200);
            decimal remaining = amount-(used200*200);
            int used100 = (int)(remaining/100);
            if (used100 > notes100)
            {
                Console.WriteLine("ATM does not have enough suitable notes.");
                break;
            }
            balance-=amount;
            dailyWithdraw += amount;
            sessionWithdraw+= amount;
            notes200 -= used200;
            notes100 -= used100;
            Console.WriteLine("Withdrawal successful.");
            Console.WriteLine("Take: " +used200+" x 200, "+used100+" x 100");
            Console.WriteLine("Remaining Balance: " + balance.ToString("N2") + " EGP");
            break;
        }
        case 3:
        {
            Console.Write("How many banknotes do you want to deposit?");
            string? countIn = Console.ReadLine();
            int count;
            bool validCount= int.TryParse(countIn, out count);
            if (!validCount||count<=0)
            {
                Console.WriteLine("Invalid number of banknotes!");
                break;
            }
            decimal total = 0m;
            int deposit200 = 0, deposit100 = 0;
            for (int i = 1; i <= count; i++)
            {
                Console.Write("Enter amount of "+i+" in banknotes: ");
                string noteIn=Console.ReadLine();
                decimal note;
                bool valid = decimal.TryParse(noteIn, out note);
                if (!valid || (note != 100 && note != 200))
                {
                    Console.WriteLine("Invalid banknote! Only 100 and 200 EGP are accepted.");
                    continue;
                }
                if (total+note>20000)
                {
                    Console.WriteLine("Deposit limit of 20000 EGP exceeded! stopped,accepted notes are kept.");
                    break;
                }

                total += note;
                if (note == 200) deposit200++;
                else deposit100++;
            }

            if (total == 0)
            {
                Console.WriteLine("No deposit was made.");
            }
            else
            {
                balance +=total;
                notes200 += deposit200;
                notes100 += deposit100;
                Console.WriteLine("Deposit successful!");
                Console.WriteLine("Deposited Amount: " +total.ToString("N2") + " EGP");
                Console.WriteLine("New Balance: " + balance.ToString("N2") + " EGP");
            }
            break;
        }
        case 4:
            running = false;
            Console.WriteLine("Thank you for using our ATM.");
            break;
        default:
            Console.WriteLine("Invalid choice!");
            break;
    }
}
string status;
if (balance> basicBalance) status = "Increased";
else if (balance <basicBalance) status = "Decreased";
else status = "Unchanged";
Console.WriteLine();
Console.WriteLine("SESSION SUMMARY:");
Console.WriteLine("Opening balance : " + basicBalance.ToString("N2") + " EGP");
Console.WriteLine("Total withdrawn : " + sessionWithdraw.ToString("N2") + " EGP");
Console.WriteLine("Total deposited : " + sessionDeposit.ToString("N2") + " EGP");
Console.WriteLine("Final balance   : " + balance.ToString("N2") + " EGP");
Console.WriteLine("Balance status  : " + status);