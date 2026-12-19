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
