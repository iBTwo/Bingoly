using Bingoly.Models;
using Bingoly.Services.Implementations;
using Bingoly.Services.Interfaces;
using Bingoly.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SQLitePCL;
using System.IO;
using System.Windows;

namespace Bingoly
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static Mutex? _mutex;
        public static IServiceProvider Builder { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            _mutex = new Mutex(true, "BingolyApp_SingleInstance", out bool isNewInstance);

            if (!isNewInstance)
            {
                using var messageBoxMutex = new Mutex(true, "BingolyApp_MessageBox", out bool canShowMessage);

                if (canShowMessage)
                {
                    MessageBox.Show("Ứng dụng đang chạy!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                Shutdown();
                return;
            }

            Batteries_V2.Init();

            var services = new ServiceCollection();

            // Đăng ký ViewModels
            ConfigureServices(services);

            Builder = services.BuildServiceProvider();

            // Tự động tạo tables nếu chưa có
            using (var scope = Builder.CreateScope())
            {
                var contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<ApplicationDbContext>>();
                using var context = contextFactory.CreateDbContext();

                try
                {
                    // Try to query a table - if tables don't exist, this will throw
                    var hasData = context.UserProfiles.Any();
                }
                catch
                {
                    // Tables don't exist, create them
                    context.Database.EnsureCreated();
                }
            }

            base.OnStartup(e);

            var mainWindow = new MainView
            {
                DataContext = Builder.GetRequiredService<MainViewModel>()
            };

            mainWindow.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // Đăng ký DbContextFactory thay vì DbContext trực tiếp để tránh memory leak
            services.AddDbContextFactory<ApplicationDbContext>(options =>
            {
                // Sử dụng cùng config như trong ApplicationDbContext.OnConfiguring
                string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                string folderPath = Path.Combine(appDataPath, "Bingoly");
                string dbPath = Path.Combine(folderPath, "bingoly.db");
                Directory.CreateDirectory(folderPath);
                options.UseSqlite($"Data Source={dbPath};Password=Bingoly_SecureKey_2025!@#");
            });

            // Đăng ký các menu ViewModels
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<VocabularyViewModel>();
            services.AddSingleton<IVocabularyService, VocabularyService>();
            services.AddSingleton<PracticeViewModel>();
            services.AddSingleton<IPracticeService, PracticeService>();
            services.AddSingleton<StatisticsViewModel>();
            services.AddSingleton<IStatisticService, StatisticService>();
            services.AddSingleton<EstablishViewModel>();
            services.AddSingleton<IEstablishService, EstablishService>();

            services.AddSingleton<IShowDialogService, ShowDialogService>();
            services.AddTransient<IDialogOfVocabService, DialogOfVocabService>();
            services.AddTransient<ICategoryService, CategoryService>();

            services.AddSingleton<IVoiceService, VoiceService>();

            services.AddSingleton<PracticeWindowViewModel>();
            services.AddTransient<DialogListCategoryViewModel>();
        }
    }

}
