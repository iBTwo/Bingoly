using Bingoly.Models;
using Bingoly.Services.Implementations;
using Bingoly.Services.Interfaces;
using Bingoly.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Bingoly
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider Builder { get; private set; } = null!;
        protected override void OnStartup(StartupEventArgs e)
        {
            var services = new ServiceCollection();

            // Đăng ký ViewModels
            ConfigureServices(services);

            Builder = services.BuildServiceProvider();

            base.OnStartup(e);

            var mainWindow = new MainView
            {
                DataContext = Builder.GetRequiredService<MainViewModel>()
            };

            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Đăng ký data context
            services.AddDbContext<ApplicationDbContext>();

            // Đăng ký các menu ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<VocabularyViewModel>();
            services.AddSingleton<PracticeViewModel>();
            services.AddSingleton<StatisticsViewModel>();
            services.AddSingleton<IVocabularyService, VocabularyService>();

            services.AddSingleton<IShowDialogService, ShowDialogService>();
            services.AddTransient<IDialogOfVocabService, DialogOfVocabService>();
            services.AddTransient<ICategoryService, CategoryService>();

            services.AddSingleton<IVoiceService, VoiceService>();

        }
    }

}
