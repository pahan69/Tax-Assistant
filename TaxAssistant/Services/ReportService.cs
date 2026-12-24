using Microsoft.EntityFrameworkCore;
using TaxAssistant.Data;
using TaxAssistant.Models;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.Services;

public class ReportService : IReportService
{
    private readonly IDbContextFactory<TaxDbContext> _factory;

    public ReportService(IDbContextFactory<TaxDbContext> factory)
    {
        _factory = factory;
    }

    public TaxpayerReport GetTaxpayerReport(int taxpayerId)
    {
        using var db = _factory.CreateDbContext();

        // Берём из базы начисления выбранного лица.
        var charges = db.Charges.Where(c => c.TaxpayerId == taxpayerId).ToList();

        // Считаем итоги уже в памяти.
        return new TaxpayerReport
        {
            Charges = charges,
            Count = charges.Count,
            TotalAmount = charges.Sum(c => c.Amount),
            OverdueCount = charges.Count(c => c.IsOverdue)
        };
    }
}