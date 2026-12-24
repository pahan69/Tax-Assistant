using System;
using System.Collections.Generic;
using System.Text;

namespace TaxAssistant.Services.Abstractions
{
    //Контракт модуля М6 (Отчёты): сводные отчёты
    public interface IReportService
    {
        //Сводный отчёт по всем налогоплательщикам
        string BuildSummaryReport();
    }
}
