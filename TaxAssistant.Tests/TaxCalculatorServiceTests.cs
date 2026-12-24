using TaxAssistant.Services;
using Xunit;

namespace TaxAssistant.Tests;

public class TaxCalculatorServiceTests
{
    // Доход ниже порога: 1 000 000 × 13% = 130 000
    [Fact]
    public void CalculateNdfl_NizhePoroga_Trinadcat()
    {
        var service = new TaxCalculatorService();

        decimal tax = service.CalculateNdfl(1000000m);

        Assert.Equal(130000m, tax);
    }

    // Ровно на пороге: 5 000 000 × 13% = 650 000 (15% ещё не включается)
    [Fact]
    public void CalculateNdfl_RovnoPyatMln_Shestsot50()
    {
        var service = new TaxCalculatorService();

        decimal tax = service.CalculateNdfl(5000000m);

        Assert.Equal(650000m, tax);
    }

    // Свыше порога: 650 000 + (6 000 000 − 5 000 000) × 15% = 800 000
    [Fact]
    public void CalculateNdfl_SvyshePoroga_Vklyuchaetsya15()
    {
        var service = new TaxCalculatorService();

        decimal tax = service.CalculateNdfl(6000000m);

        Assert.Equal(800000m, tax);
    }

    // Нет дохода — нет налога
    [Fact]
    public void CalculateNdfl_NetDohoda_Nol()
    {
        var service = new TaxCalculatorService();

        decimal tax = service.CalculateNdfl(0m);

        Assert.Equal(0m, tax);
    }
}