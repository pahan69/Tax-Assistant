using TaxAssistant.Models;

namespace TaxAssistant.Services.Abstractions;

// Контракт модуля M6 (Отчёты).
public interface IReportService
{
    // Сводный отчёт по одному налогоплательщику (по его ID).
    TaxpayerReport GetTaxpayerReport(int taxpayerId);
}