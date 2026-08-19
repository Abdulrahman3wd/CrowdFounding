using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using OflinePOS.Data.Helpers;

namespace OflinePOS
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
                    fonts.AddFont("Yantramanav-Bold.ttf", "YantramanavBold");
                    fonts.AddFont("Yantramanav-Light.ttf", "YantramanavLight");
                    fonts.AddFont("Yantramanav-Medium.ttf", "YantramanavMedium");
                    fonts.AddFont("Yantramanav-Regular.ttf", "YantramanavRegular");

                }).UseMauiCommunityToolkit()
;

#if DEBUG
            builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<DatabaseServices>();

            return builder.Build();


        }
    }
}
