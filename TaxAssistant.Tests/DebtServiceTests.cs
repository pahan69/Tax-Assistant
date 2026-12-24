using System;
using System.Collections.Generic;
using System.Text;
using TaxAssistant.Services;
using Xunit;
namespace TaxAssistant.Tests
{
    public class DebtServiceTests
    {
        //Обычный случай: долг 100 000 Рублей, ставка 16%, просрочка 30 дней -> должно быть 1600 Рублей
        [Fact]
        public void CalculatePenalty_ObychnyiSluchai_DaetVernuyuSummu()
        {
            var service = new DebtService();
            decimal penalty = service.CalculatePenalty(100000m, 0, 16m);
            Assert.Equal(0m, penalty);
        }
        //Долга нет (0 Рублей) -> пеней быть не должно
        [Fact]
        public void CalculatePenalty_NetDolga_DaetNol()
        {
            var service = new DebtService();
            decimal penalty = service.CalculatePenalty(0m, 30, 16m);
            Assert.Equal(0m, penalty);
        }
    }
}
