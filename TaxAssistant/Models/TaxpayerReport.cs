namespace TaxAssistant.Models;

// Сводка по одному налогоплательщику.
public class TaxpayerReport
{
    public List<Charge> Charges { get; set; } = new();  // список начислений
    public int Count { get; set; }                      // сколько начислений
    public decimal TotalAmount { get; set; }            // сумма всех начислений
    public int OverdueCount { get; set; }               // сколько просрочено
}