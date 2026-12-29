using Microsoft.Extensions.Logging;
using Services;
using SQLitePCL;
using ViewModels;
using Views;

namespace MyResterant;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        // אתחול ספקי SQLite הנייטיביים לכל הפלטפורמות
        Batteries_V2.Init();

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // רישום שירות בסיס הנתונים כ-Singleton (מופע יחיד לכל חיי האפליקציה)
        builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

        // רישום כל ה-ViewModels בהזרקת תלויות (Dependency Injection)
        builder.Services.AddTransient<WelcomeViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<AddRatingViewModel>();
        builder.Services.AddTransient<PreferencesViewModel>();
        builder.Services.AddTransient<ResultsViewModel>();
        builder.Services.AddTransient<HistoryViewModel>();
        builder.Services.AddTransient<UpdateProfileViewModel>();
        builder.Services.AddTransient<AdminViewModel>();
        builder.Services.AddTransient<AboutViewModel>();
        builder.Services.AddTransient<ContactViewModel>();

        // רישום כל ה-Views בהזרקת תלויות
        builder.Services.AddTransient<WelcomePage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<AddRatingPage>();
        builder.Services.AddTransient<PreferencesPage>();
        builder.Services.AddTransient<ResultsPage>();
        builder.Services.AddTransient<HistoryPage>();
        builder.Services.AddTransient<UpdateProfilePage>();
        builder.Services.AddTransient<AdminPage>();
        builder.Services.AddTransient<AboutPage>();
        builder.Services.AddTransient<ContactPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
