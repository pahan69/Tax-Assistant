using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Services.Abstractions
{
    //Контракт М3 (Задолженности): долги, пени, штрафы
    public interface IDebtService
    {
        //Расчитать пени: сумма долга x ставка x число дней просрочки
        // черновик
        decimal CalculatePenalty(decimal debtAmount, int overdueDays);
    }
}
