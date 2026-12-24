using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TaxAssistant.Models;

// Начисление налога — таблица "Начисления" в базе Access.
[Table("Начисления")]
public class Charge
{
    [Key]
    [Column("ID_Начисления")]
    public int Id { get; set; }

    [Column("ID_Налогоплательщика")]
    public int TaxpayerId { get; set; }

    [Column("Сумма налога")]
    public decimal Amount { get; set; }

    [Column("Дата уплаты налога")]
    public DateTime DueDate { get; set; }               // срок уплаты

    [Column("Фактическая дата уплаты налога")]
    public DateTime? PaidDate { get; set; }             // когда реально оплатили (может быть пусто)

    // Просрочено ли (вычисляется, не из базы):
    // если не оплачено — сравниваем с сегодня; если оплачено — платёж позже срока.
    [NotMapped]
    public bool IsOverdue => PaidDate == null ? DateTime.Today > DueDate : PaidDate > DueDate;
}