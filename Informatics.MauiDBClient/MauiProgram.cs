using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Informatics.MauiDBClient.Contexts;
using Informatics.MauiDBClient.Interfaces;
using Informatics.MauiDBClient.Services;
using Informatics.MauiDBClient.ViewModels;
using Informatics.MauiDBClient.Pages;

namespace Informatics.MauiDBClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var assembly = Assembly.GetExecutingAssembly();
        string appsettingsFileName = "Informatics.MauiDBClient.appsettings.json";
        using (var stream = assembly.GetManifestResourceStream(appsettingsFileName))
        {
            if (stream != null)
            {
                var tempConfig = new ConfigurationBuilder()
                    .AddJsonStream(stream)
                    .Build();

                builder.Configuration.AddConfiguration(tempConfig);
            }
        }

        builder.Services.AddDbContext<LibraryContext>(options =>
        {
            var connectionString = builder.Configuration["ConnectionStrings:LibraryDb"];
            options.UseSqlServer(connectionString, sql =>
            {
                sql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
                sql.CommandTimeout(30);
            });
        });

        // Services
        builder.Services.AddScoped<IMemberService, MemberService>();
        builder.Services.AddScoped<ILoanService, LoanService>();
        builder.Services.AddScoped<IBookService, BookService>();

        // ViewModels 
        builder.Services.AddTransient<MemberDetailsViewModel>();
        builder.Services.AddSingleton<MemberViewModel>();
        builder.Services.AddSingleton<BookViewModel>();
        builder.Services.AddSingleton<LoanViewModel>();
        builder.Services.AddTransient<BookAddViewModel>();
        builder.Services.AddTransient<LoanAddViewModel>();

        // Pages 
        builder.Services.AddTransient<MemberPage>();
        builder.Services.AddTransient<MemberDetailsPage>();
        builder.Services.AddTransient<AddMemberPage>();
        builder.Services.AddTransient<LoanPage>();
        builder.Services.AddTransient<BookPage>();
        builder.Services.AddTransient<AddLoanPage>();


#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}



