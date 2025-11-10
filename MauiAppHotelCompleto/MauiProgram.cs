using Microsoft.Extensions.Logging;

namespace MauiAppHotelCompleto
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
                    fonts.AddFont("Kalam-Bold.ttf", "KalamBold");
                    fonts.AddFont("Kalam-Light.ttf", "KalamLight");
                    fonts.AddFont("Kalam-Regular.ttf", "Kalam");
                    fonts.AddFont("Englebert-Regular.ttf", "Englebert");
                    fonts.AddFont("Lexend-Regular.ttf", "Lexend");
                    fonts.AddFont("Outifit-Medium.ttf", "OutfitMedium");
                    fonts.AddFont("Outifit-Bold.ttf", "Outfit");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
