using Microsoft.EntityFrameworkCore;
using TaxAssistant.Data;
using TaxAssistant.Models;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.Services;

public class TaxpayerService : ITaxpayerService
{
    private readonly IDbContextFactory<TaxDbContext> _factory;

    // "Фабрика контекстов" даст свежее подключение к базе на каждый запрос.
    public TaxpayerService(IDbContextFactory<TaxDbContext> factory)
    {
        _factory = factory;
    }

    public List<Taxpayer> GetAll()
    {
        using var db = _factory.CreateDbContext();
        return db.Taxpayers.ToList();
    }

    public Taxpayer? FindByInn(long inn)
    {
        using var db = _factory.CreateDbContext();
        return db.Taxpayers.FirstOrDefault(t => t.Inn == inn);
    }

    public List<Taxpayer> GetByType(TaxpayerType type)
    {
        using var db = _factory.CreateDbContext();
        return db.Taxpayers.Where(t => t.TypeId == (int)type).ToList();
    }
}