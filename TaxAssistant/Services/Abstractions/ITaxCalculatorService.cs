namespace TaxAssistant.Services.Abstractions;

// Контракт модуля M2 (Калькулятор НДФЛ).
public interface ITaxCalculatorService
{
    // НДФЛ: 13% до 5 млн, 15% на сумму свыше 5 млн.
    decimal CalculateNdfl(decimal taxableIncome);
}