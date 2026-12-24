using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Services.Abstractions
{
    //Контракт М3 (Задолженности): долги, пени, штрафы
    public interface IDebtService
    {
        //Расчитать пени за просрочку
        // Формула (как в Налоговом кодексе для ФизЛица)
        decimal CalculatePenalty(decimal debtAmount, int overdueDays, decimal keyRatePercent);
    }
}
