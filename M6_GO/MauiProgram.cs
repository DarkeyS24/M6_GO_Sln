using M6_GO.MVVM.Views;
using M6_GO.Services;
using Microsoft.Extensions.Logging;

namespace M6_GO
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
#endif

            builder.Services.AddSingleton<IConnectionService, ConnectionService>();
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<MauiSplash>();
            builder.Services.AddTransient<ListPage>();

            return builder.Build();
        }
    }
}
