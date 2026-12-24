using System;
using System.Collections.Generic;
using System.Text;
//Налоговая декларация налогоплательщика за год
namespace TaxAssistant.Models
{
    public class Declaration
    {
        public int Id { get; set; }                   // номер записи в базе
        public int TaxpayerId { get; set; }           // чья декларация — ссылка на налогоплательщика (M1)
      public int Year { get; set; }                 // отчётный год
        public decimal TotalIncome { get; set; }      // суммарный доход за год, ₽
        public decimal TotalDeductions { get; set; }  // суммарные вычеты за год, ₽
    }
}
