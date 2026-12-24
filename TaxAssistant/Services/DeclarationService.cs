using System;
using System.Collections.Generic;
using System.Text;
using TaxAssistant.Services.Abstractions;
namespace TaxAssistant.Services
{
    //Реализация логики модуля М4 (Декларатор)
    public class DeclarationService : IDeclarationService
    {
        public decimal CalculateTaxableBase(decimal totalIncome, decimal totalDeductions)
        {
            // Нет дохода — нет и базы.
            if (totalIncome <= 0)
                return 0m;

            decimal baseAmount = totalIncome - totalDeductions;

            // Вычеты не могут сделать базу отрицательной.
            return baseAmount > 0 ? baseAmount : 0m;
        }
    }
}
