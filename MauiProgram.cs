using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using SkiaSharp.Views.Maui.Controls.Hosting;
using Microcharts.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Hosting;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView.Maui;

namespace ServiceTrack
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

            builder.UseMauiApp<App>()
                 .UseLiveCharts()   
                .UseSkiaSharp()
                   .UseSkiaSharp(true)
                   .UseMauiCommunityToolkit();



#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
