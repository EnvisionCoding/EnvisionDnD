using EnvisionDnD.Services;
using EnvisionDnD.Views;

namespace EnvisionDnD
{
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

            // Services
            builder.Services.AddSingleton<DatabaseService>();
            builder.Services.AddSingleton<CharacterService>();
            builder.Services.AddSingleton<CampaignService>();

            // Pages
            builder.Services.AddTransient<SelectCharacterPage>();
            builder.Services.AddTransient<SelectCampaignPage>();

            return builder.Build();
        }
    }
}
