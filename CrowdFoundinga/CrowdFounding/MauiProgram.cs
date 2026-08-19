using Microsoft.Extensions.Logging;
using Microsoft.Maui.Platform;

namespace CrowdFounding
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
#if ANDROID

 Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("NoUnderline", (h, v) =>
            {
                h.PlatformView.BackgroundTintList= Android.Content.Res.ColorStateList.ValueOf(Colors.Transparent.ToPlatform());
            });

#endif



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
