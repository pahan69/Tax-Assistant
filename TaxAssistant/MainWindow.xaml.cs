using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaxAssistant.ViewModels;
using TaxAssistant.Views;

namespace TaxAssistant;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Taxpayers_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new TaxpayerView
        {
            DataContext = App.Services.GetRequiredService<TaxpayerViewModel>()
        };
    }

    private void Calculator_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new CalculatorView
        {
            DataContext = App.Services.GetRequiredService<CalculatorViewModel>()
        };
    }

    private void Debts_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new DebtView
        {
            DataContext = App.Services.GetRequiredService<DebtViewModel>()
        };
    }

    private void Declaration_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new DeclarationView
        {
            DataContext = App.Services.GetRequiredService<DeclarationViewModel>()
        };
    }

    private void Report_Click(object sender, RoutedEventArgs e)
    {
        MainContent.Content = new ReportView
        {
            DataContext = App.Services.GetRequiredService<ReportViewModel>()
        };
    }
}