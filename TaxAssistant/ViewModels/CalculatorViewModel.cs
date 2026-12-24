using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxAssistant.Models;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.ViewModels;

// "Мозг" экрана Калькулятор НДФЛ (теперь с выбором налогоплательщика).
public partial class CalculatorViewModel : ViewModelBase
{
    private readonly ITaxCalculatorService _calculator;

    // Просим ОБА сервиса: расчёт + список людей (оба уже зарегистрированы в DI).
    public CalculatorViewModel(ITaxCalculatorService calculator, ITaxpayerService
taxpayerService)
    {
        _calculator = calculator;
        Taxpayers = taxpayerService.GetAll();   // загружаем список из базы
    }

    [ObservableProperty] private List<Taxpayer> taxpayers = new();  // список для выпадашки
    [ObservableProperty] private Taxpayer? selectedTaxpayer;        // выбранное лицо
    [ObservableProperty] private decimal income;                   // облагаемый доход, ₽
    [ObservableProperty] private decimal ndfl;                     // результат

    [RelayCommand]
    private void Calculate()
    {
        Ndfl = _calculator.CalculateNdfl(Income);
    }
}