using System;
using System.Collections.Generic;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.ViewModels
{
    //Мозг экрана Задолженности: хранит введённые данные и считает пени
    public partial class DebtViewModel : ViewModelBase
    {
        private readonly IDebtService _debtService;

        // IDebtService нам "подаст" DI-контейнер (помнишь розетку?).
        public DebtViewModel(IDebtService debtService)
        {
            _debtService = debtService;
        }

        [ObservableProperty] private decimal debtAmount;            // сумма долга, ₽
        [ObservableProperty] private int overdueDays;              // дней просрочки
        [ObservableProperty] private decimal keyRatePercent = 16m; // ставка ЦБ, % (по умолч. 16)
        [ObservableProperty] private decimal penalty;              // результат — пени

        // Кнопка "Рассчитать" вызовет этот метод.
        [RelayCommand]
        private void Calculate()
        {
            Penalty = _debtService.CalculatePenalty(DebtAmount, OverdueDays, KeyRatePercent);
        }
    }
}
