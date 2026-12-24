using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Models
{
    //Одна налоговая задолженность (долг налогоплательщика)
    public class TaxDebt
    {
        public int Id { get; set; } //Номер в БД
        public int TaxpayerId { get; set; } //Чей долг - ссылка на налогоплат. (М1)
        public decimal Amount { get; set; } //Сумма долга (в рублях, естественно)
        public DateTime DueDate { get; set; } //Крайний срок уплаты
        public bool IsPaid { get; set; } //Погашен ли долг
    }
}
