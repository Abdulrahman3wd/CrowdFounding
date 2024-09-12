using Microsoft.Extensions.Logging;

namespace CrowdFounding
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
                    fonts.AddFont("OpenSansRegular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSansSemibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MontserratBold.ttf", "MontserratBold");
                    fonts.AddFont("MontserratExtraBold.ttf", "MontserratExtraBold");
                    fonts.AddFont("MontserratSemiBold.ttf", "MontserratSemiBold");
                    fonts.AddFont("MontserratRegular.ttf", "MontserratRegular");
                }).ConfigureMauiHandlers( handlers =>
                {

#if ANDROID
                handlers.AddHandler(typeof(Shell), typeof(Platforms.Android.CustomeShell));
#endif

                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
