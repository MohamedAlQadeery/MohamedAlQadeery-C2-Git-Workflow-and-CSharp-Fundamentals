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
    var netSales = grossMonthlySalesRevenue - returnedProductsValue;
    // ========== REPORT ==========
    Console.WriteLine($"Employee Name: {employeeName}");
    Console.WriteLine($"Net Sales: {netSales}");

}
else
{
    Console.WriteLine($"Error: {errorMessage}");

}