using TaxAssistant.Models;

namespace TaxAssistant.Services.Abstractions;

// Контракт модуля M1 (Учёт налогоплательщиков).
public interface ITaxpayerService
{
    List<Taxpayer> GetAll();                      // все налогоплательщики
    Taxpayer? FindByInn(long inn);                // найти по ИНН (null, если нет)
    List<Taxpayer> GetByType(TaxpayerType type);  // фильтр: физлица / юрлица
}