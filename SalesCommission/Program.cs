// ========== EMPLOYEE DATA ==========
string employeeName = "Mona Adel";
decimal basicSalary = 8000m;
decimal grossSales = 210000m;
decimal returnedProducts = 6000m;
decimal monthlyTarget = 120000m;

const decimal ZeroAmount = 0m;
const decimal PercentageMultiplier = 100m;
const decimal AchievementThreshold50Percent = 50m;
const decimal AchievementThreshold100Percent = 100m;
const decimal AchievementThreshold150Percent = 150m;
const decimal CommissionRateBelow50Percent = 0m;
const decimal CommissionRateFrom50Percent = 0.02m;
const decimal CommissionRateFrom100Percent = 0.05m;
const decimal CommissionRateFrom150Percent = 0.08m;
const decimal ReturnPenaltyThresholdPercent = 10m;
const decimal ReturnPenaltyFraction = 0.5m;
const decimal BonusMaximumReturnRatePercent = 5m;
const decimal PerformanceBonusAmountEgp = 2000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = "";

if (basicSalary < ZeroAmount)
{
    isValid = false;
    errorMessage = "Error: Basic salary cannot be negative.";
}
else if (grossSales < ZeroAmount)
{
    isValid = false;
    errorMessage = "Error: Gross sales cannot be negative.";
}
else if (returnedProducts < ZeroAmount)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot be negative.";
}
else if (returnedProducts > grossSales)
{
    isValid = false;
    errorMessage = "Error: Returned products value cannot exceed gross sales.";
}
else if (monthlyTarget <= ZeroAmount)
{
    isValid = false;
    errorMessage = "Error: Monthly target must be greater than zero.";
}

if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossSales - returnedProducts;
    decimal targetAchievement = netSales / monthlyTarget * PercentageMultiplier;
    decimal commissionRate;

    if (targetAchievement < AchievementThreshold50Percent)
    {
        commissionRate = CommissionRateBelow50Percent;
    }
    else if (targetAchievement < AchievementThreshold100Percent)
    {
        commissionRate = CommissionRateFrom50Percent;
    }
    else if (targetAchievement < AchievementThreshold150Percent)
    {
        commissionRate = CommissionRateFrom100Percent;
    }
    else
    {
        commissionRate = CommissionRateFrom150Percent;
    }

    decimal originalCommission = netSales * commissionRate;
    decimal returnRate = ZeroAmount;

    if (grossSales > ZeroAmount)
    {
        returnRate = returnedProducts / grossSales * PercentageMultiplier;
    }

    decimal commissionDeduction = ZeroAmount;

    if (returnRate > ReturnPenaltyThresholdPercent)
    {
        commissionDeduction = originalCommission * ReturnPenaltyFraction;
    }

    decimal finalCommission = originalCommission - commissionDeduction;
    decimal performanceBonus = ZeroAmount;

    if (targetAchievement >= AchievementThreshold150Percent && returnRate <= BonusMaximumReturnRatePercent)
    {
        performanceBonus = PerformanceBonusAmountEgp;
    }

    decimal finalCompensation = basicSalary + finalCommission + performanceBonus;

    // ========== REPORT ==========
    string performanceStatus;

    if (targetAchievement >= AchievementThreshold150Percent)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievement >= AchievementThreshold100Percent)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievement >= AchievementThreshold50Percent)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }

    Console.WriteLine("==================================================");
    Console.WriteLine("                 MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("==================================================");
    Console.WriteLine($"Employee Name                 : {employeeName}");
    Console.WriteLine($"Basic Salary                  : {basicSalary:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Gross Sales                   : {grossSales:N2} EGP");
    Console.WriteLine($"Returned Products             : {returnedProducts:N2} EGP");
    Console.WriteLine($"Net Sales                     : {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target                : {monthlyTarget:N2} EGP");
    Console.WriteLine($"Target Achievement            : {targetAchievement:N2}%");
    Console.WriteLine($"Return Rate                   : {returnRate:N2}%");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Commission Rate               : {commissionRate:P0}");
    Console.WriteLine($"Original Commission           : {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction          : {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission              : {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus             : {performanceBonus:N2} EGP");
    Console.WriteLine("--------------------------------------------------");
    Console.WriteLine($"Final Compensation            : {finalCompensation:N2} EGP");
    Console.WriteLine($"Performance Status            : {performanceStatus}");
}
else
{
    Console.WriteLine(errorMessage);
}