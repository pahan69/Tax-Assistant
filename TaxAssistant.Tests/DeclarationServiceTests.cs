using System;
using System.Collections.Generic;
using System.Text;
using TaxAssistant.Services;
using Xunit;
namespace TaxAssistant.Tests
{
    public class DeclarationServiceTests
    {
        // Обычный случай: доход 1 000 000 − вычеты 200 000 = база 800 000
        [Fact]
        public void CalculateTaxableBase_ObychnyiSluchai_DaetRaznicu()
        {
            var service = new DeclarationService();

            decimal result = service.CalculateTaxableBase(1000000m, 200000m);

            Assert.Equal(800000m, result);
        }

        // Вычеты больше дохода → база не уходит в минус, должна быть 0
        [Fact]
        public void CalculateTaxableBase_VychetyBolsheDohoda_DaetNol()
        {
            var service = new DeclarationService();

            decimal result = service.CalculateTaxableBase(100000m, 150000m);

            Assert.Equal(0m, result);
        }

        // Дохода нет → база 0
        [Fact]
        public void CalculateTaxableBase_NetDohoda_DaetNol()
        {
            var service = new DeclarationService();

            decimal result = service.CalculateTaxableBase(0m, 50000m);

            Assert.Equal(0m, result);
        }
    }
}
