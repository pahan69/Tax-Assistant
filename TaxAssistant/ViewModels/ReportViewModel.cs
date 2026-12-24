using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaxAssistant.Models;
using TaxAssistant.Services.Abstractions;

namespace TaxAssistant.ViewModels;

// "Мозг" экрана Отчёты: выбор лица → сводка по нему.
public partial class ReportViewModel : ViewModelBase
{
    private readonly IReportService _reportService;

    public ReportViewModel(IReportService reportService, ITaxpayerService taxpayerService)
    {
        _reportService = reportService;
        Taxpayers = taxpayerService.GetAll();   // список для выпадашки
    }

    [ObservableProperty] private List<Taxpayer> taxpayers = new();
    [ObservableProperty] private Taxpayer? selectedTaxpayer;
    [ObservableProperty] private TaxpayerReport? report;

    [RelayCommand]
    private void BuildReport()
    {
        if (SelectedTaxpayer == null) return;

        try
        {
            Report = _reportService.GetTaxpayerReport(SelectedTaxpayer.Id);
        }
        catch (Exception ex)
        {
            // Показываем понятное сообщение вместо аварийного закрытия.
            System.Windows.MessageBox.Show(
                ex.InnerException?.Message ?? ex.Message,
                "Ошибка при формировании отчёта");
        }
    }
}