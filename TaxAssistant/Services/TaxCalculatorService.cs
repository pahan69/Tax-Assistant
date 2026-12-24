using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.Services;

public class TaxCalculatorService : ITaxCalculatorService
{
    private const decimal Threshold = 5_000_000m;   // порог 5 млн ₽

    public decimal CalculateNdfl(decimal taxableIncome)
    {
        // Нет дохода — нет налога.
        if (taxableIncome <= 0)
            return 0m;

        decimal tax;
        if (taxableIncome <= Threshold)
        {
            // Весь доход облагается по 13%.
            tax = taxableIncome * 0.13m;
        }
        else
        {
            // 13% с первых 5 млн + 15% с превышения.
            tax = Threshold * 0.13m + (taxableIncome - Threshold) * 0.15m;
        }

        return Math.Round(tax, 2);
    }
}