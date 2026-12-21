using System.Globalization;
CultureInfo culture = CultureInfo.InvariantCulture;

DateTime applicationDate;
string fullName;
string nationalId;
string email;
DateTime dateOfBirth;
DateTime employmentStartDate;
decimal monthlyNetIncome;
decimal monthlyLivingExpenses;
decimal existingMonthlyDebtPayments;
decimal requestedAmount;
int durationInMonths;
decimal annualInterestRate;

//story 2.1
applicationDate = DateTime.ParseExact(Console.ReadLine() ?? "", "dd/MM/yyyy", culture);
fullName = Console.ReadLine() ?? "";
nationalId = Console.ReadLine() ?? "";
email = Console.ReadLine() ?? "";
dateOfBirth = DateTime.ParseExact(Console.ReadLine() ?? "", "dd/MM/yyyy", culture);
employmentStartDate = DateTime.ParseExact(Console.ReadLine() ?? "", "dd/MM/yyyy", culture);
monthlyNetIncome = decimal.Parse(Console.ReadLine() ?? "", culture);
monthlyLivingExpenses = decimal.Parse(Console.ReadLine() ?? "", culture);
existingMonthlyDebtPayments = decimal.Parse(Console.ReadLine() ?? "", culture);
requestedAmount = decimal.Parse(Console.ReadLine() ?? "", culture);
durationInMonths = int.Parse(Console.ReadLine() ?? "", culture);
annualInterestRate = decimal.Parse(Console.ReadLine() ?? "", culture);

bool validNationalId = true;
if (nationalId.Length != 14)
{
    validNationalId = false;
}
else
{
    for (int i = 0; i < nationalId.Length; i++)
    {
        if (nationalId[i] < '0' || nationalId[i] > '9')
        {
            validNationalId = false;
            break;
        }
    }
}
if (!validNationalId)
{
    Console.WriteLine("Error: National identification number must contain exactly 14 digits.");
    return;
}

if (dateOfBirth > applicationDate)
{
    Console.WriteLine("Error: Date of birth cannot be in the future.");
    return;
}

if (employmentStartDate > applicationDate)
{
    Console.WriteLine("Error: Employment start date cannot be in the future.");
    return;
}

if (employmentStartDate < dateOfBirth)
{
    Console.WriteLine("Error: Employment start date cannot be earlier than the date of birth.");
    return;
}

if (monthlyNetIncome <= 0)
{
    Console.WriteLine("Error: Monthly net income must be greater than zero.");
    return;
}

if (monthlyLivingExpenses < 0)
{
    Console.WriteLine("Error: Monthly living expenses cannot be negative.");
    return;
}

if (existingMonthlyDebtPayments < 0)
{
    Console.WriteLine("Error: Existing monthly debt payments cannot be negative.");
    return;
}

if (requestedAmount <= 0)
{
    Console.WriteLine("Error: Requested financing amount must be greater than zero.");
    return;
}

if (durationInMonths <= 0)
{
    Console.WriteLine("Error: Financing duration must be greater than zero.");
    return;
}

if (annualInterestRate < 0)
{
    Console.WriteLine("Error: Annual interest rate cannot be negative.");
    return;
}

fullName = fullName.Trim().ToLower(culture);
string normalName = "";
bool next = true;
for (int i = 0; i < fullName.Length; i++)
{
    if (fullName[i] == ' ')
    {
        normalName += ' ';
        next = true;
    }
    else
    {
        if (next)
        {
            normalName += char.ToUpper(fullName[i], culture);
            next = false;
        }
        else
        {
            normalName += fullName[i];
        }
    }
}
fullName = normalName;

email = email.Trim().ToLower(culture);
int index = email.IndexOf('@');
string emailProvider = email.Substring(index + 1);

int age = applicationDate.Year - dateOfBirth.Year;
if (applicationDate.Month < dateOfBirth.Month || (applicationDate.Month == dateOfBirth.Month && applicationDate.Day < dateOfBirth.Day))
{
    age--;
}

int employmentMonths = (applicationDate.Year - employmentStartDate.Year) * 12 + applicationDate.Month - employmentStartDate.Month;
if (applicationDate.Day < employmentStartDate.Day)
{
    employmentMonths--;
}

string lastFour = nationalId.Substring(10);
string maskedNationalId = "**********" + lastFour;
string customerReference = "LN-" + applicationDate.ToString("yyyyMMdd", culture) + "-" + lastFour;

//story 2.2
decimal monthlyRate = annualInterestRate / (12m * 100m);
decimal power = 1m;
decimal reducingInstallment;
for (int i = 1; i <= durationInMonths; i++)
{
    power *= (1m + monthlyRate);
}
if (annualInterestRate == 0)
{
    reducingInstallment = requestedAmount / durationInMonths;
}
else
{
    reducingInstallment = requestedAmount * monthlyRate * power / (power - 1m);
}
reducingInstallment = Math.Round(reducingInstallment, 2, MidpointRounding.AwayFromZero);

decimal disposableIncome = monthlyNetIncome - monthlyLivingExpenses - existingMonthlyDebtPayments;
decimal currentDti = (existingMonthlyDebtPayments / monthlyNetIncome) * 100m;
decimal totalMonthlyDebt = existingMonthlyDebtPayments + reducingInstallment;
decimal updatedDti = (totalMonthlyDebt / monthlyNetIncome) * 100m;
decimal remainingIncome = monthlyNetIncome - monthlyLivingExpenses - totalMonthlyDebt;

//story 2.3
decimal flatTotalInterest = Math.Round(requestedAmount * (annualInterestRate / 100m) * durationInMonths / 12m, 2, MidpointRounding.AwayFromZero);
decimal flatTotalRepayment = requestedAmount + flatTotalInterest;
decimal flatInstallment = Math.Round(flatTotalRepayment / durationInMonths, 2, MidpointRounding.AwayFromZero);
decimal remainingBalance = requestedAmount;
decimal totalInterestReducing = 0m;
for (int i = 1; i <= durationInMonths; i++)
{
    decimal monthlyInterest = Math.Round(remainingBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
    decimal payment;
    if (i == durationInMonths)
    {
        payment = remainingBalance + monthlyInterest;
    }
    else
    {
        payment = reducingInstallment;
    }
    totalInterestReducing += monthlyInterest;
    remainingBalance -= payment - monthlyInterest;
}
decimal reducingTotalRepayment = requestedAmount + totalInterestReducing;

decimal installmentDifference = Math.Abs(flatInstallment - reducingInstallment);
decimal interestDifference = Math.Abs(flatTotalInterest - totalInterestReducing);
decimal repaymentDifference = Math.Abs(flatTotalRepayment - reducingTotalRepayment);
string lowerCostPlan;
if (flatTotalRepayment < reducingTotalRepayment)
{
    lowerCostPlan = "Flat Interest";
}
else if (reducingTotalRepayment < flatTotalRepayment)
{
    lowerCostPlan = "Reducing Balance";
}
else
{
    lowerCostPlan = "Both plans cost the same";
}

//story 2.4
bool approved = true;
string rejectionReasons = "";
if (age < 21 || age > 60)
{
    approved = false;
    rejectionReasons += "Customer age must be between 21 and 60 years.\n";
}
if (monthlyNetIncome < 5000m)
{
    approved = false;
    rejectionReasons += "Monthly net income must be at least 5,000.00 EGP.\n";
}
if (employmentMonths < 6)
{
    approved = false;
    rejectionReasons += "Employment duration must be at least 6 completed months.\n";
}
if (durationInMonths < 6 || durationInMonths > 60)
{
    approved = false;
    rejectionReasons += "Financing duration must be between 6 and 60 months.\n";
}
if (requestedAmount > 500000m)
{
    approved = false;
    rejectionReasons += "Requested financing amount must not exceed 500,000.00 EGP.\n";
}
if (updatedDti > 40m)
{
    approved = false;
    rejectionReasons += "Updated debt-to-income ratio must not exceed 40.00%.\n";
}
if (remainingIncome < 2000m)
{
    approved = false;
    rejectionReasons += "Remaining monthly income must be at least 2,000.00 EGP.\n";
}

string riskLevel;
if (updatedDti <= 20m)
{
    riskLevel = "Low Risk";
}
else if (updatedDti <= 30m)
{
    riskLevel = "Medium Risk";
}
else if (updatedDti <= 40m)
{
    riskLevel = "High Risk";
}
else
{
    riskLevel = "Unacceptable Risk";
}

//story 2.5
DateTime firstPaymentDate = applicationDate.AddMonths(1);
DateTime finalPaymentDate = applicationDate.AddMonths(durationInMonths);
if (approved)
{
    Console.WriteLine("APPROVED");
    Console.WriteLine("First Payment Date : " + firstPaymentDate.ToString("dd/MM/yyyy", culture));
    Console.WriteLine("Final Payment Date : " + finalPaymentDate.ToString("dd/MM/yyyy", culture));
}
else
{
    Console.WriteLine("REJECTED");
    Console.WriteLine("Rejection Reasons: ");
    Console.Write(rejectionReasons);
}
Console.WriteLine("Risk Level: " + riskLevel);

if (approved)
{
    decimal scheduleBalance = requestedAmount;
    Console.WriteLine("Monthly Repayment Schedule (Reducing Balance, EGP)");
    Console.WriteLine($"{"No.",5} {"Due Date",12} {"Opening Balance",16} {"Payment",12} {"Interest",12} {"Principal",12} {"Closing Balance",16}");
    for (int i = 1; i <= durationInMonths; i++)
    {
        DateTime dueDate = applicationDate.AddMonths(i);
        decimal monthlyInterest = Math.Round(scheduleBalance * monthlyRate, 2, MidpointRounding.AwayFromZero);
        decimal payment;
        if (i == durationInMonths)
        {
            payment = scheduleBalance + monthlyInterest;
        }
        else
        {
            payment = reducingInstallment;
        }
        decimal principal = payment - monthlyInterest;
        decimal closingBalance = scheduleBalance - principal;
        Console.WriteLine(
            $"{i,5} {dueDate.ToString("dd/MM/yyyy", culture),12} " +
            $"{scheduleBalance,16:N2} {payment,12:N2} " +
            $"{monthlyInterest,12:N2} {principal,12:N2} " +
            $"{closingBalance,16:N2}");
        scheduleBalance = closingBalance;
    }
}