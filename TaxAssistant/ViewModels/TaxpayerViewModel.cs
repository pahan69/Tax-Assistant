using CommunityToolkit.Mvvm.ComponentModel;
using TaxAssistant.Models;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.ViewModels;

// "Мозг" экрана Учёт: при открытии загружает список из базы.
public partial class TaxpayerViewModel : ViewModelBase
{
    [ObservableProperty] private List<Taxpayer> taxpayers = new();

    public TaxpayerViewModel(ITaxpayerService taxpayerService)
    {
        // Забираем всех налогоплательщиков из базы и кладём в список для экрана.
        Taxpayers = taxpayerService.GetAll();
    }
}