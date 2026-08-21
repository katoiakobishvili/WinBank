using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WinBank.Core.Services;
using WinBank.Infrastructure;
using WinBank.Presentation;
using WinBank.Presentation.BottomMenu;

namespace WinBank
{
    internal static class Program
    {
        public readonly static string connStr = "Server=.\\SQLEXPRESS;Database=WinBankDB;Trusted_Connection=True;TrustServerCertificate=True";
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(connStr));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();
            services.AddScoped<ITransactionService, TransactionService>();
            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<IFormsNavigator, FormsNavigator>();

            services.AddTransient<Login>();
            services.AddTransient<RegisterForm>();
            services.AddTransient<MainPage>();
            services.AddTransient<AddAccountForm>();
            services.AddTransient<PersonalPageForm>();
            services.AddTransient<SettingsPageForm>();
            services.AddTransient<TransactionForm>();
            services.AddTransient<TransactionsHistoryForm>();

            ApplicationConfiguration.Initialize();
            var providedServices = services.BuildServiceProvider();
            using (var scope = providedServices.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                DbSeeder.Seed(dbContext);
            }
            Application.Run(providedServices.GetRequiredService<Login>());
        }
    }
}