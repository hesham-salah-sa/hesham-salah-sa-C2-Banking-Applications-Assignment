const int correctPin = 1234;
const int maxAttempts = 3;

int attemptsLeft = maxAttempts;
bool isAuthenticated = false;

const decimal openingBalance = 15000m;

decimal balance = openingBalance;

const decimal minimumWithdrawal = 100m;
const decimal maximumWithdrawal = 5000m;
const decimal dailyWithdrawalLimit = 10000m;

decimal totalWithdrawn = 0m;

int notes200 = 20;
int notes100 = 30;

Console.WriteLine("================================");
Console.WriteLine("          BANK ATM");
Console.WriteLine("================================");

while (attemptsLeft > 0 && !isAuthenticated)
{
    Console.Write("Enter PIN: ");

    string? input = Console.ReadLine();

    if (int.TryParse(input, out int enteredPin)
        && enteredPin == correctPin)
    {
        isAuthenticated = true;
        Console.WriteLine("Authentication successful.");
    }
    else
    {
        attemptsLeft--;

        Console.WriteLine(
            $"Wrong PIN. Attempts left: {attemptsLeft}");
    }
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked.");
}
else
{
    bool isRunning = true;

    while (isRunning)
    {
        Console.WriteLine();
        Console.WriteLine("================================");
        Console.WriteLine("           ATM MENU");
        Console.WriteLine("================================");
        Console.WriteLine("1. Check Balance");
        Console.WriteLine("2. Withdraw Cash");
        Console.WriteLine("3. Deposit Cash");
        Console.WriteLine("4. Exit");

        Console.Write("Choose: ");

        string? choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                Console.WriteLine(
                    $"Current Balance: {balance:N2} EGP");
                break;

            case "2":
                Console.WriteLine("Withdrawal feature coming next.");
                break;

            case "3":
                Console.WriteLine("Deposit feature coming next.");
                break;

            case "4":
                isRunning = false;
                Console.WriteLine("Thank you for using our ATM.");
                break;

            default:
                Console.WriteLine("Invalid menu choice.");
                break;
        }
    }
}