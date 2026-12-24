using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TaxAssistant.Models;
namespace TaxAssistant.Data
{
    //Единая точка входа в БД
    //Через неё весь код читает и пишет данные. Пока тут только налогоплательщики
    //Каждый модуль потом добавит сбла свою строчку DbSet
    public class TaxDbContext : DbContext
    {
        public TaxDbContext(DbContextOptions<TaxDbContext> options) : base(options)
        {
        }
        //Таблица налогоплательщиков
        public DbSet<Taxpayer> Taxpayers => Set<Taxpayer>();
        //Таблица задолженностей (Модуль М3)
        public DbSet<TaxDebt> Debts => Set<TaxDebt>();
        // Таблица деклараций (модуль M4)
        public DbSet<Declaration> Declarations => Set<Declaration>();
        public DbSet<Charge> Charges => Set<Charge>();   // начисления (M6)
    }
}
