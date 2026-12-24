using System.Configuration;
using System.Data;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
namespace TaxAssistant
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        //Фабрика объектов. К ней будут обращаться окна и экраны
        public static ServiceProvider Services { get; private set; } = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();
            //Тут у нас регистрируется главное окно
            //Каждый модуль позже добавит свои сервисы и view-модели:
            //service.AddSingleton<IDebtService, DebtService>(); (это будет в М3)
            services.AddSingleton<MainWindow>();
            Services = services.BuildServiceProvider();
            //Просим у "фабрики" готовое окно и показываем его
            var main = Services.GetRequiredService<MainWindow>();
            main.Show();
            base.OnStartup(e);
        }
    }

}
