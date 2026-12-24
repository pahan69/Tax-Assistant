using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;
using TaxAssistant.Services.Abstractions;

// "Мозг" экрана Декларатор: считает налоговую базу.
namespace TaxAssistant.ViewModels
{
    public partial class DeclarationViewModel : ViewModelBase
    {
        private readonly IDeclarationService _declarationService;

        public DeclarationViewModel(IDeclarationService declarationService)
        {
            _declarationService = declarationService;
        }

        [ObservableProperty] private decimal totalIncome;      // доход за год, ₽
        [ObservableProperty] private decimal totalDeductions;  // вычеты за год, ₽
        [ObservableProperty] private decimal taxableBase;      // результат — налоговая база

        [RelayCommand]
        private void Calculate()
        {
            TaxableBase = _declarationService.CalculateTaxableBase(TotalIncome, TotalDeductions);
        }
    }
}
