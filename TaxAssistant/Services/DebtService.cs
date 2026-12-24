using System;
using System.Collections.Generic;
using System.Text;
using TaxAssistant.Services.Abstractions;
namespace TaxAssistant.Services
{
    //Реализация логики модуля М3(Задолженности)
    public class DebtService : IDebtService
    {
        public decimal CalculatePenalty(decimal debtAmount, int overdueDays, decimal keyRatePercent)
        {
            //Защита от бессмыслицы: нет долга, нет просрочки или нет ставки - пеней нет
            if (debtAmount <= 0 || overdueDays <= 0 || keyRatePercent <= 0)
                return 0m;
            // Дневная ставка пеней = 1/300 ключевой ставки
            decimal dailyRate = keyRatePercent / 100m / 300m;
            decimal penalty = debtAmount * dailyRate * overdueDays;
            //Округляем до копеек (2 знака после запятой)
            return Math.Round(penalty, 2);
        }
    }
}
