// ========== EMPLOYEE DATA ==========
var employeeName = "Mona Adel";
decimal basicMonthlySalary = 8000m;
decimal grossMonthlySalesRevenue = 210000m;             
decimal returnedProductsValue = 6000m;               
decimal monthlySalesTarget = 120000m;

// ========== VALIDATION ==========
bool isValid = true;
string errorMessage = string.Empty;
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

    // ========== REPORT ==========
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");

}
else
{
    Console.WriteLine(errorMessage);

}