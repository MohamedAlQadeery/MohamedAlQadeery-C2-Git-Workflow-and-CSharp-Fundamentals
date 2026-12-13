// ========== EMPLOYEE DATA ==========
var employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000m;
decimal grossMonthlySalesRevenue = 210000m;             
decimal returnedProductsValue = 6000m;               
decimal monthlySalesTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = string.Empty;

if (basicMonthlySalary < 0)
{
    isValid = false;
    errorMessage = "Basic salary cannot be negative.";
}
else if (grossMonthlySalesRevenue < 0)
{
    isValid = false;
    errorMessage = "Gross sales cannot be negative.";
}
else if (returnedProductsValue < 0)
{
    isValid = false;
    errorMessage = "Returned products value cannot be negative.";
}else if (returnedProductsValue > grossMonthlySalesRevenue)
{
    isValid = false;
    errorMessage = "Returned products value cannot exceed gross sales.";
}
else if (monthlySalesTarget <= 0)
{
    isValid = false;
    errorMessage = "Monthly target must be greater than zero.";
}



if (isValid)
{
    // ========== CALCULATIONS ==========
    decimal netSales = grossMonthlySalesRevenue - returnedProductsValue;
    decimal targetAchievementPercentage = netSales / monthlySalesTarget * 100;
    decimal commissionRate = 0m;

    if (targetAchievementPercentage >= 150)
    {
        commissionRate = 8m;
    }
    else if (targetAchievementPercentage >= 100)
    {
        commissionRate = 5m;
    }
    else if (targetAchievementPercentage >= 50)
    {
        commissionRate = 2m;
    }

    decimal originalCommission = netSales * commissionRate / 100;


    decimal returnRatePercentage = 0m;
    if (grossMonthlySalesRevenue > 0)
    {
        returnRatePercentage = returnedProductsValue / grossMonthlySalesRevenue * 100;
    }
    decimal commissionDeduction = 0m;
    if (returnRatePercentage > 10)
    {
        commissionDeduction = originalCommission * 50 / 100;
    }

    decimal finalCommission = originalCommission - commissionDeduction;

    decimal performanceBonus = 0m;
    if (targetAchievementPercentage >= 150 && returnRatePercentage <= 5)
    {
        performanceBonus = 2000m;
    }

    decimal finalCompensation = basicMonthlySalary + finalCommission + performanceBonus;


    // ========== REPORT ==========
    Console.WriteLine("=================================");
    Console.WriteLine("MONTHLY SALES COMPENSATION REPORT");
    Console.WriteLine("=================================");
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Basic Salary: {basicMonthlySalary:N2} EGP");
    Console.WriteLine("---------------------------------");
    Console.WriteLine($"Gross Sales: {grossMonthlySalesRevenue:N2} EGP");
    Console.WriteLine($"Returned Products: {returnedProductsValue:N2} EGP");
    Console.WriteLine($"Net Sales: {netSales:N2} EGP");
    Console.WriteLine($"Monthly Target: {monthlySalesTarget:N2} EGP");
    Console.WriteLine($"Target Achievement: {targetAchievementPercentage:N2}%");
    Console.WriteLine($"Return Rate: {returnRatePercentage:N2}%");
    Console.WriteLine("---------------------------------");
    Console.WriteLine($"Commission Rate: {commissionRate}%");
    Console.WriteLine($"Original Commission: {originalCommission:N2} EGP");
    Console.WriteLine($"Commission Deduction: {commissionDeduction:N2} EGP");
    Console.WriteLine($"Final Commission: {finalCommission:N2} EGP");
    Console.WriteLine($"Performance Bonus: {performanceBonus:N2} EGP");
    Console.WriteLine("---------------------------------");
    Console.WriteLine($"Final Compensation: {finalCompensation:N2} EGP");
    string performanceStatus = "";
    if (targetAchievementPercentage >= 150)
    {
        performanceStatus = "Outstanding";
    }
    else if (targetAchievementPercentage >= 100)
    {
        performanceStatus = "Target Achieved";
    }
    else if (targetAchievementPercentage >= 50)
    {
        performanceStatus = "Below Target";
    }
    else
    {
        performanceStatus = "Needs Improvement";
    }
    Console.WriteLine($"Performance Status: {performanceStatus}");
    Console.WriteLine("=================================");

}
else
{
    Console.WriteLine($"Error: {errorMessage}");
}