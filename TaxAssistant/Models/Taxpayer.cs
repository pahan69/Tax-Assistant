using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Models
{
 //Базовый налогоплательщик
 //На него будут ссылаться другие модули
 //Коллега, то есть. Ангелина, пиши мне тут М1 (Учёт), я на тебя надеюсь
public class Taxpayer
    {
        public int Id { get; set; } //Айдишник в БД
        public string Inn { get; set; } = string.Empty; //ИНН
        public string Name { get; set; } = string.Empty; //ФИО, либо название организации

    }
}
