using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using TaxAssistant.Services;
using TaxAssistant.Services.Abstractions;
using TaxAssistant.ViewModels;

namespace TaxAssistant
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static ServiceProvider Services { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            // --- Модуль M3 (Задолженности) ---
            services.AddSingleton<IDebtService, DebtService>();
            services.AddTransient<DebtViewModel>();

            // --- Модуль M4 (Декларатор) ---
            services.AddSingleton<IDeclarationService, DeclarationService>();
            services.AddTransient<DeclarationViewModel>();

            // Главное окно
            services.AddSingleton<MainWindow>();

            Services = services.BuildServiceProvider();

            var main = Services.GetRequiredService<MainWindow>();
            main.Show();

            base.OnStartup(e);
        }
    }

}
