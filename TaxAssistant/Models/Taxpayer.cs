using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace TaxAssistant.Models
{
    // Тип налогоплательщика (справочник в базе: 0 = физлицо, 1 = юрлицо)
    public enum TaxpayerType
    {
        Individual = 0,   // ФизЛицо
        Legal = 1         // ЮрЛицо
    }

    // Налогоплательщик — привязан к таблице "Налогоплательщики" в базе Access.
    [Table("Налогоплательщики")]
    public class Taxpayer
    {
        [Key]
        [Column("ID_Налогоплательщика")]
        public int Id { get; set; }

        [Column("ИНН")]
        public long Inn { get; set; }

        [Column("ID_Типа")]
        public int TypeId { get; set; }                 // 0 = физлицо, 1 = юрлицо

        [Column("ФИО/Наименование")]
        public string Name { get; set; } = string.Empty;

        [Column("Паспорт")]
        public long? Passport { get; set; }

        [Column("ID_Инспекции")]
        public int? InspectionId { get; set; }

        [Column("Город регистрации")]
        public string City { get; set; } = string.Empty;

        // Удобный текстовый тип (не из базы, вычисляется из TypeId)
        [NotMapped]
        public TaxpayerType Type => (TaxpayerType)TypeId;
        // Текст типа для показа на экране
        [NotMapped]
        public string TypeName => TypeId == 0 ? "Физлицо" : "Юрлицо";
    }
}
