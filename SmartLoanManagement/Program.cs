using System;
using System.Text;

Console.WriteLine("==============================================");
Console.WriteLine("       SMART LOAN MANAGEMENT SYSTEM");
Console.WriteLine("==============================================");

Console.Write("Application Date (DD/MM/YYYY): ");
DateTime applicationDate =
    DateTime.ParseExact(
        Console.ReadLine()!,
        "dd/MM/yyyy",
        null);

Console.Write("Full Name: ");
string fullName = Console.ReadLine()!;

Console.Write("National ID: ");
string nationalId = Console.ReadLine()!;

Console.Write("Email: ");
string email = Console.ReadLine()!;

Console.Write("Date of Birth (DD/MM/YYYY): ");
DateTime dateOfBirth =
    DateTime.ParseExact(
        Console.ReadLine()!,
        "dd/MM/yyyy",
        null);

Console.Write("Employment Start Date (DD/MM/YYYY): ");
DateTime employmentStartDate =
    DateTime.ParseExact(
        Console.ReadLine()!,
        "dd/MM/yyyy",
        null);

Console.Write("Monthly Net Income: ");
decimal monthlyIncome =
    decimal.Parse(Console.ReadLine()!);

Console.Write("Monthly Living Expenses: ");
decimal monthlyExpenses =
    decimal.Parse(Console.ReadLine()!);

Console.Write("Existing Monthly Debt Payments: ");
decimal existingDebt =
    decimal.Parse(Console.ReadLine()!);

Console.Write("Requested Financing Amount: ");
decimal requestedAmount =
    decimal.Parse(Console.ReadLine()!);

Console.Write("Financing Duration (Months): ");
int durationMonths =
    int.Parse(Console.ReadLine()!);

Console.Write("Annual Interest Rate (%): ");
decimal annualInterestRate =
    decimal.Parse(Console.ReadLine()!);

fullName = fullName.Trim();

string normalizedName = "";

bool capitalizeNext = true;

foreach (char character in fullName.ToLower())
{
    if (char.IsWhiteSpace(character))
    {
        normalizedName += ' ';
        capitalizeNext = true;
    }
    else if (capitalizeNext)
    {
        normalizedName += char.ToUpper(character);
        capitalizeNext = false;
    }
    else
    {
        normalizedName += character;
    }
}

fullName = normalizedName;

email = email.Trim().ToLower();

int atIndex = email.LastIndexOf('@');

string emailProvider =
    email.Substring(atIndex + 1);

string maskedNationalId =
    "**********" +
    nationalId.Substring(nationalId.Length - 4);

int age =
    applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month &&
     applicationDate.Day < dateOfBirth.Day))
{
    age--;
}

int employmentMonths =
    (applicationDate.Year - employmentStartDate.Year) * 12
    + applicationDate.Month
- employmentStartDate.Month;

if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

