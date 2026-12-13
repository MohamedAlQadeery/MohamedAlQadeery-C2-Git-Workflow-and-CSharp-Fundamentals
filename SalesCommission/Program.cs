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
    var netSales = grossMonthlySalesRevenue - returnedProductsValue;
    var targetAchievementPercentage = netSales / monthlySalesTarget * 100;
    // ========== REPORT ==========
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");

}
else
{
    Console.WriteLine(errorMessage);

}