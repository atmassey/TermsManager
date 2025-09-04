using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using TermsManager.Data;

namespace TermsManager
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

#if DEBUG
    		builder.Logging.AddDebug();
            builder.UseLocalNotification();
#endif
            builder.Services.AddSingleton<Database>();
            return builder.Build();
        }
    }
}
