const int correctPin = 1234;
const int maxAttempts = 3;

int attemptsLeft = maxAttempts;
bool isAuthenticated = false;

const decimal openingBalance = 15000m;

decimal balance = openingBalance;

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
    Console.WriteLine("Welcome to the ATM.");
}