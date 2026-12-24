using Microsoft.EntityFrameworkCore;
using TaxAssistant.Data;
using TaxAssistant.Models;
using TaxAssistant.Services;
using Xunit;

namespace TaxAssistant.Tests;

public class TaxpayerServiceTests
{
    // Мини-"фабрика" контекстов с базой В ПАМЯТИ (только для тестов).
    private class InMemoryFactory : IDbContextFactory<TaxDbContext>
    {
        private readonly DbContextOptions<TaxDbContext> _options;
        public InMemoryFactory(string dbName)
        {
            _options = new DbContextOptionsBuilder<TaxDbContext>()
                .UseInMemoryDatabase(dbName)
                .Options;
        }
        public TaxDbContext CreateDbContext() => new TaxDbContext(_options);
    }

    // Готовим сервис и кладём в "базу" двух тестовых людей.
    private TaxpayerService CreateServiceWithData(string dbName)
    {
        var factory = new InMemoryFactory(dbName);
        using (var db = factory.CreateDbContext())
        {
            db.Taxpayers.Add(new Taxpayer { Id = 1, Inn = 111, TypeId = 0, Name = "Физик" });
            db.Taxpayers.Add(new Taxpayer { Id = 2, Inn = 222, TypeId = 1, Name = "Фирма" });
            db.SaveChanges();
        }
        return new TaxpayerService(factory);
    }

    [Fact]
    public void GetAll_VozvraschaetVseh()
    {
        var service = CreateServiceWithData("db_all");

        var result = service.GetAll();

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public void FindByInn_NahoditNuzhnogo()
    {
        var service = CreateServiceWithData("db_inn");

        var found = service.FindByInn(222);

        Assert.NotNull(found);
        Assert.Equal("Фирма", found!.Name);
    }
    [Fact]
    public void GetByType_FiltruetTolkoYurLic()
    {
        var service = CreateServiceWithData("db_type");

        var legals = service.GetByType(TaxpayerType.Legal);

        Assert.Single(legals);
        Assert.Equal("Фирма", legals[0].Name);
    }
}