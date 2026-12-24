using System.Data.OleDb;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using EntityFrameworkCore.Jet;
using TaxAssistant.Data;
using TaxAssistant.Services;
using TaxAssistant.Services.Abstractions;
using TaxAssistant.ViewModels;
using System.IO;
using System.Text.Json;

namespace TaxAssistant;

public partial class App : Application
{
    public static ServiceProvider Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        // Ловим ЛЮБЫЕ необработанные ошибки интерфейса и показываем их текст.
        DispatcherUnhandledException += (s, args) =>
        {
            System.Windows.MessageBox.Show(
                args.Exception.InnerException?.Message ??
args.Exception.Message,
                "Необработанная ошибка");
            args.Handled = true;   // не даём программе закрыться
        };

        var services = new ServiceCollection();

        // --- Подключение к базе Access (модуль M1) ---
        // Путь к базе читаем из appsettings.json (он лежит рядом с программой).
        string dbPath = "";
        try
        {
            string settingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            string json = File.ReadAllText(settingsPath);
            using JsonDocument doc = JsonDocument.Parse(json);
            dbPath = doc.RootElement.GetProperty("DatabasePath").GetString() ?? "";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Не удалось прочитать appsettings.json:\n" + ex.Message,
                            "Ошибка настроек");
        }

        string connStr = $@"Provider=Microsoft.ACE.OLEDB.16.0;Data Source={dbPath};";
        services.AddDbContextFactory<TaxDbContext>(options =>
            options.UseJet(connStr, OleDbFactory.Instance));

        // --- Модуль M1 (Учёт налогоплательщиков) ---
        services.AddTransient<ITaxpayerService, TaxpayerService>();
        services.AddTransient<TaxpayerViewModel>();

        // --- Модуль M2 (Калькулятор НДФЛ) ---
        services.AddSingleton<ITaxCalculatorService, TaxCalculatorService>();
        services.AddTransient<CalculatorViewModel>();

        // --- Модуль M3 (Задолженности) ---
        services.AddSingleton<IDebtService, DebtService>();
        services.AddTransient<DebtViewModel>();

        // --- Модуль M4 (Декларатор) ---
        services.AddSingleton<IDeclarationService, DeclarationService>();
        services.AddTransient<DeclarationViewModel>();

        // --- Модуль M6 (Отчёты) ---
        services.AddTransient<IReportService, ReportService>();
        services.AddTransient<ReportViewModel>();

        // Главное окно
        services.AddSingleton<MainWindow>();

        Services = services.BuildServiceProvider();

        var main = Services.GetRequiredService<MainWindow>();
        main.Show();

        base.OnStartup(e);
    }
}