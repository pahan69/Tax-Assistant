using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Services.Abstractions
{
    //Контракт модуля М4 (Декларатор): сбор данных для декларации
    public interface IDeclarationService
    {
        // Налоговая база = доход − вычеты (но не меньше нуля).
        decimal CalculateTaxableBase(decimal totalIncome, decimal totalDeductions);
    }
}
