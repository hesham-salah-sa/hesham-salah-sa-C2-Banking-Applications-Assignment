using System;
using System.Text;

Console.WriteLine(new string('=', 80));
Console.WriteLine($"{new string(' ', (80 - "SMART LOAN MANAGEMENT SYSTEM".Length) / 2)}SMART LOAN MANAGEMENT SYSTEM");
Console.WriteLine(new string('=', 80));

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

// Normalize customer information.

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

// Calculate customer age.

int age =
    applicationDate.Year - dateOfBirth.Year;

if (applicationDate.Month < dateOfBirth.Month ||
    (applicationDate.Month == dateOfBirth.Month &&
     applicationDate.Day < dateOfBirth.Day))
{
    age--;
}

// Calculate completed employment months.

int employmentMonths =
    (applicationDate.Year - employmentStartDate.Year) * 12
    + applicationDate.Month
    - employmentStartDate.Month;

if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

// Validate customer information.

string? validationError = null;

if (nationalId.Length != 14)
{
    validationError =
        "Error: National identification number must contain exactly 14 digits.";
}
else
{
    foreach (char digit in nationalId)
    {
        if (!char.IsDigit(digit))
        {
            validationError =
                "Error: National identification number must contain exactly 14 digits.";
            break;
        }
    }
}

if (validationError == null && dateOfBirth > applicationDate)
{
    validationError =
        "Error: Date of birth cannot be in the future.";
}

if (validationError == null &&
    employmentStartDate > applicationDate)
{
    validationError =
        "Error: Employment start date cannot be in the future.";
}

if (validationError == null &&
    employmentStartDate < dateOfBirth)
{
    validationError =
        "Error: Employment start date cannot be earlier than the date of birth.";
}

if (validationError == null && monthlyIncome <= 0)
{
    validationError =
        "Error: Monthly net income must be greater than zero.";
}

if (validationError == null && monthlyExpenses < 0)
{
    validationError =
        "Error: Monthly living expenses cannot be negative.";
}

if (validationError == null && existingDebt < 0)
{
    validationError =
        "Error: Existing monthly debt payments cannot be negative.";
}

if (validationError == null && requestedAmount <= 0)
{
    validationError =
        "Error: Requested financing amount must be greater than zero.";
}

if (validationError == null && durationMonths <= 0)
{
    validationError =
        "Error: Financing duration must be greater than zero.";
}

if (validationError == null && annualInterestRate < 0)
{
    validationError =
        "Error: Annual interest rate cannot be negative.";
}

if (validationError != null)
{
    Console.WriteLine(validationError);
    return;
}

// Generate customer reference and mask National ID.

string customerReference =
    $"LN-{applicationDate:yyyyMMdd}-{nationalId.Substring(10, 4)}";

string maskedNationalId =
    "**********" +
    nationalId.Substring(nationalId.Length - 4);

// Calculate monthly interest rate.

decimal monthlyRate =
    annualInterestRate / 1200m;

// Calculate reducing balance installment.

decimal reducingInstallment;

if (monthlyRate == 0m)
{
    reducingInstallment =
        requestedAmount / durationMonths;
}
else
{
    decimal factor =
        (decimal)Math.Pow(
            (double)(1m + monthlyRate),
            durationMonths);

    reducingInstallment =
        requestedAmount * monthlyRate * factor
        / (factor - 1m);
}

reducingInstallment = Math.Round(
    reducingInstallment,
    2,
    MidpointRounding.AwayFromZero);

// Calculate financial position.

decimal disposableIncome =
    monthlyIncome - monthlyExpenses - existingDebt;

decimal currentDTI =
    existingDebt / monthlyIncome * 100m;

decimal totalMonthlyDebt =
    existingDebt + reducingInstallment;

decimal updatedDTI =
    totalMonthlyDebt / monthlyIncome * 100m;

decimal remainingMonthlyIncome =
    monthlyIncome - monthlyExpenses - totalMonthlyDebt;

// Calculate flat interest plan.

decimal flatTotalInterest =
    requestedAmount * annualInterestRate * durationMonths
    / 1200m;

flatTotalInterest = Math.Round(
    flatTotalInterest,
    2,
    MidpointRounding.AwayFromZero);

decimal flatTotalRepayment =
    requestedAmount + flatTotalInterest;

decimal flatInstallment =
    Math.Round(
        flatTotalRepayment / durationMonths,
        2,
        MidpointRounding.AwayFromZero);

// Calculate reducing balance repayment totals.

decimal reducingTotalInterest = 0m;
decimal reducingTotalRepayment = 0m;
decimal scheduleOpeningBalance = requestedAmount;

for (int month = 1; month <= durationMonths; month++)
{
    decimal openingBalance = scheduleOpeningBalance;

    decimal interest = Math.Round(
        openingBalance * monthlyRate,
        2,
        MidpointRounding.AwayFromZero);

    decimal payment = reducingInstallment;

    if (month == durationMonths)
    {
        payment = Math.Round(
            openingBalance + interest,
            2,
            MidpointRounding.AwayFromZero);
    }

    decimal principal = payment - interest;

    decimal closingBalance = Math.Round(
        openingBalance - principal,
        2,
        MidpointRounding.AwayFromZero);

    if (month == durationMonths)
    {
        principal = openingBalance;
        closingBalance = 0m;
    }

    reducingTotalInterest += interest;
    reducingTotalRepayment += payment;

    scheduleOpeningBalance = closingBalance;
}

// Compare the two financing plans.

decimal installmentDifference =
    Math.Abs(flatInstallment - reducingInstallment);

decimal interestDifference =
    Math.Abs(flatTotalInterest - reducingTotalInterest);

decimal repaymentDifference =
    Math.Abs(flatTotalRepayment - reducingTotalRepayment);

string cheaperPlan;

if (flatTotalRepayment < reducingTotalRepayment)
{
    cheaperPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    cheaperPlan = "Reducing Balance";
}
else
{
    cheaperPlan = "Both plans cost the same";
}

// Assess application eligibility.

bool isApproved = true;

StringBuilder rejectionReasons = new StringBuilder();

if (age < 21 || age > 60)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Customer age must be between 21 and 60 years.");
}

if (monthlyIncome < 5000m)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Monthly net income must be at least 5,000.00 EGP.");
}

if (employmentMonths < 6)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Employment duration must be at least 6 completed months.");
}

if (durationMonths < 6 || durationMonths > 60)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Financing duration must be between 6 and 60 months.");
}

if (requestedAmount > 500000m)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Requested financing amount must not exceed 500,000.00 EGP.");
}

if (updatedDTI > 40m)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Updated debt-to-income ratio must not exceed 40.00%.");
}

if (remainingMonthlyIncome < 2000m)
{
    isApproved = false;

    rejectionReasons.AppendLine(
        "Remaining monthly income must be at least 2,000.00 EGP.");
}

// Determine risk classification.

string riskLevel;

if (updatedDTI <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDTI <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDTI <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

// Display financing report.

Console.WriteLine();
Console.WriteLine(new string('=', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT".Length) / 2)}SMART LOAN MANAGEMENT SYSTEM - FINANCING REPORT");

Console.WriteLine(new string('=', 80));

Console.WriteLine(
    $"Customer Reference                    : {customerReference}");

Console.WriteLine(
    $"Application Date                      : {applicationDate:dd/MM/yyyy}");

Console.WriteLine(new string('-', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "CUSTOMER PROFILE".Length) / 2)}CUSTOMER PROFILE");

Console.WriteLine($"Full Name                             : {fullName}");
Console.WriteLine($"National ID                            : {maskedNationalId}");
Console.WriteLine($"Email                                  : {email}");
Console.WriteLine($"Email Provider                         : {emailProvider}");
Console.WriteLine($"Date of Birth                          : {dateOfBirth:dd/MM/yyyy}");
Console.WriteLine($"Age                                    : {age} years");

Console.WriteLine(
    $"Employment Start Date                 : {employmentStartDate:dd/MM/yyyy}");

Console.WriteLine(
    $"Employment Duration                   : {employmentMonths} months");

Console.WriteLine(new string('-', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "REQUESTED FINANCING".Length) / 2)}REQUESTED FINANCING");

Console.WriteLine(
    $"Financing Amount                      : {requestedAmount:N2} EGP");

Console.WriteLine(
    $"Financing Duration                    : {durationMonths} months");

Console.WriteLine(
    $"Annual Interest Rate                  : {annualInterestRate:N2}%");

Console.WriteLine(new string('-', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "FINANCIAL POSITION".Length) / 2)}FINANCIAL POSITION");

Console.WriteLine(
    $"Monthly Net Income                    : {monthlyIncome:N2} EGP");

Console.WriteLine(
    $"Monthly Living Expenses               : {monthlyExpenses:N2} EGP");

Console.WriteLine(
    $"Existing Monthly Debt Payments        : {existingDebt:N2} EGP");

Console.WriteLine(
    $"Disposable Income Before Financing    : {disposableIncome:N2} EGP");

Console.WriteLine(
    $"Current Debt-to-Income Ratio          : {currentDTI:N2}%");

Console.WriteLine(
    $"Total Monthly Debt After Financing    : {totalMonthlyDebt:N2} EGP");

Console.WriteLine(
    $"Updated Debt-to-Income Ratio          : {updatedDTI:N2}%");

Console.WriteLine(
    $"Remaining Monthly Income              : {remainingMonthlyIncome:N2} EGP");

Console.WriteLine(new string('-', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "FINANCING PLANS COMPARISON".Length) / 2)}FINANCING PLANS COMPARISON");

Console.WriteLine(
    $"{"EGP",-30} {"Flat Interest",18} {"Reducing Balance",20} {"Difference",15}");

Console.WriteLine(
    $"{"Monthly Installment",-30} {flatInstallment,18:N2} {reducingInstallment,20:N2} {installmentDifference,15:N2}");

Console.WriteLine(
    $"{"Total Interest",-30} {flatTotalInterest,18:N2} {reducingTotalInterest,20:N2} {interestDifference,15:N2}");

Console.WriteLine(
    $"{"Total Repayment",-30} {flatTotalRepayment,18:N2} {reducingTotalRepayment,20:N2} {repaymentDifference,15:N2}");

Console.WriteLine();

Console.WriteLine(
    $"Lower Total Cost                      : {cheaperPlan}");

Console.WriteLine(new string('-', 80));

Console.WriteLine(
    $"{new string(' ', (80 - "RISK AND ELIGIBILITY".Length) / 2)}RISK AND ELIGIBILITY");

Console.WriteLine(
    $"Risk Classification                   : {riskLevel}");

Console.WriteLine(
    $"Application Decision                  : {(isApproved ? "APPROVED" : "REJECTED")}");

if (!isApproved)
{
    Console.WriteLine();

    Console.WriteLine(
        $"{new string(' ', (80 - "REJECTION REASONS".Length) / 2)}REJECTION REASONS");

    Console.Write(rejectionReasons.ToString());
}

if (isApproved)
{
    DateTime firstPaymentDate =
        applicationDate.AddMonths(1);

    DateTime finalPaymentDate =
        applicationDate.AddMonths(durationMonths);

    Console.WriteLine(
        $"First Payment Date                    : {firstPaymentDate:dd/MM/yyyy}");

    Console.WriteLine(
        $"Final Payment Date                    : {finalPaymentDate:dd/MM/yyyy}");

    Console.WriteLine(new string('-', 80));

    Console.WriteLine(
        $"{new string(' ', (80 - "MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)".Length) / 2)}MONTHLY REPAYMENT SCHEDULE (REDUCING BALANCE, EGP)");

    Console.WriteLine(
        "No. Due Date       Opening Balance      Payment     Interest     Principal   Closing Balance");

    // Display the repayment schedule.

    decimal displayOpeningBalance = requestedAmount;

    for (int month = 1; month <= durationMonths; month++)
    {
        DateTime dueDate =
            applicationDate.AddMonths(month);

        decimal openingBalance = displayOpeningBalance;

        decimal interest = Math.Round(
            openingBalance * monthlyRate,
            2,
            MidpointRounding.AwayFromZero);

        decimal payment = reducingInstallment;

        if (month == durationMonths)
        {
            payment = Math.Round(
                openingBalance + interest,
                2,
                MidpointRounding.AwayFromZero);
        }

        decimal principal = payment - interest;

        decimal closingBalance = Math.Round(
            openingBalance - principal,
            2,
            MidpointRounding.AwayFromZero);

        if (month == durationMonths)
        {
            principal = openingBalance;
            closingBalance = 0m;
        }

        Console.WriteLine(
            $"{month,3} " +
            $"{dueDate:dd/MM/yyyy} " +
            $"{openingBalance,16:N2} " +
            $"{payment,12:N2} " +
            $"{interest,11:N2} " +
            $"{principal,12:N2} " +
            $"{closingBalance,16:N2}");

        displayOpeningBalance = closingBalance;
    }
}

Console.WriteLine(new string('=', 80));