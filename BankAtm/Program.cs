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
                {
                    Console.Write("Amount to withdraw: ");

                    string? amountInput = Console.ReadLine();

                    if (!decimal.TryParse(amountInput, out decimal amount))
                    {
                        Console.WriteLine("Invalid withdrawal amount.");
                        break;
                    }

                    if (amount < minimumWithdrawal)
                    {
                        Console.WriteLine("Minimum withdrawal is 100 EGP.");
                        break;
                    }

                    if (amount > maximumWithdrawal)
                    {
                        Console.WriteLine("Maximum withdrawal is 5,000 EGP.");
                        break;
                    }

                    if (amount % 100m != 0)
                    {
                        Console.WriteLine(
                            "Amount must be a multiple of 100.");
                        break;
                    }

                    if (amount > balance)
                    {
                        Console.WriteLine("Insufficient account balance.");
                        break;
                    }

                    decimal remainingLimit =
                        dailyWithdrawalLimit - totalWithdrawn;

                    if (amount > remainingLimit)
                    {
                        Console.WriteLine("Daily withdrawal limit exceeded.");
                        break;
                    }

                    int required200 = (int)(amount / 200m);

                    int calculated200 = Math.Min(required200, notes200);

                    decimal remainingAmount =
                        amount - calculated200 * 200m;

                    int calculated100 = (int)(remainingAmount / 100m);

                    if (calculated100 > notes100)
                    {
                        Console.WriteLine(
                            "ATM cannot provide the exact amount.");
                        break;
                    }

                    // Commit the transaction only after all validations.

                    balance -= amount;
                    totalWithdrawn += amount;

                    notes200 -= calculated200;
                    notes100 -= calculated100;

                    Console.WriteLine("Withdrawal successful.");
                    Console.WriteLine(
                        $"200 EGP notes: {calculated200}");

                    Console.WriteLine(
                        $"100 EGP notes: {calculated100}");

                    Console.WriteLine(
                        $"Remaining Balance: {balance:N2} EGP");

                    break;
                }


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