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

