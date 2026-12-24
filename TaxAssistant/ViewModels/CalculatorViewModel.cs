using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.ViewModels;

// "Мозг" экрана Калькулятор НДФЛ.
public partial class CalculatorViewModel : ViewModelBase
{
    private readonly ITaxCalculatorService _calculator;

    public CalculatorViewModel(ITaxCalculatorService calculator)
    {
        _calculator = calculator;
    }

    [ObservableProperty] private decimal income;   // облагаемый доход, ₽
    [ObservableProperty] private decimal ndfl;     // результат — сумма НДФЛ

    [RelayCommand]
    private void Calculate()
    {
        Ndfl = _calculator.CalculateNdfl(Income);
    }
}