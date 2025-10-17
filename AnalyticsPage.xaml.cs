using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Maui.Controls;
using SkiaSharp;
using System;
using System.Linq;

namespace ServiceTrack
{
    public partial class AnalyticsPage : ContentPage
    {
        private readonly string _currentShopkeeperUsername;

        public AnalyticsPage(string currentShopkeeperName)
        {
            InitializeComponent();
            _currentShopkeeperUsername = currentShopkeeperName;
            LoadAnalyticsData();
        }

        private async void LoadAnalyticsData()
        {
            try
            {
                var allServices = await App.Database.GetServicesAsync();

                var userServices = allServices
                    .Where(s => s.ShopkeeperName == _currentShopkeeperUsername)
                    .ToList();

                int completedCount = userServices.Count(s => s.Status == "Completed");
                int pendingCount = userServices.Count(s => s.Status == "Pending");
                int inProgressCount = userServices.Count(s => s.Status == "In Progress");

                // Update labels
                CompletedLabel.Text = completedCount.ToString();
                PendingLabel.Text = pendingCount.ToString();
                InProgressLabel.Text = inProgressCount.ToString();

                // ✅ Pie Chart
                ServicePieChart.Series = new ISeries[]
                {
                    new PieSeries<int>
                    {
                        Values = new[] { completedCount },
                        Name = "Completed",
                        Fill = new SolidColorPaint(new SKColor(0, 200, 83)) // green
                    },
                    new PieSeries<int>
                    {
                        Values = new[] { inProgressCount },
                        Name = "In Progress",
                        Fill = new SolidColorPaint(new SKColor(33, 150, 243)) // blue
                    },
                    new PieSeries<int>
                    {
                        Values = new[] { pendingCount },
                        Name = "Pending",
                        Fill = new SolidColorPaint(new SKColor(255, 193, 7)) // amber
                    }
                };

                // ✅ Bar Chart (black text for names and axis)
                ServiceBarChart.Series = new ISeries[]
                {
                    new ColumnSeries<int>
                    {
                        Name = "Completed",
                        Values = new[] { completedCount },
                        Fill = new SolidColorPaint(new SKColor(0, 200, 83)), // green
                        DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                        DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                    },
                    new ColumnSeries<int>
                    {
                        Name = "In Progress",
                        Values = new[] { inProgressCount },
                        Fill = new SolidColorPaint(new SKColor(33, 150, 243)), // blue
                        DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                        DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                    },
                    new ColumnSeries<int>
                    {
                        Name = "Pending",
                        Values = new[] { pendingCount },
                        Fill = new SolidColorPaint(new SKColor(255, 193, 7)), // amber
                        DataLabelsPaint = new SolidColorPaint(SKColors.Black),
                        DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top
                    }
                };

                // ✅ Axis labels in black
                ServiceBarChart.XAxes = new Axis[]
                {
                    new Axis
                    {
                        Labels = new[] { "Status" },
                        LabelsPaint = new SolidColorPaint(SKColors.Black),
                        NamePaint = new SolidColorPaint(SKColors.Black)
                    }
                };

                ServiceBarChart.YAxes = new Axis[]
                {
                    new Axis
                    {
                        LabelsPaint = new SolidColorPaint(SKColors.Black),
                        NamePaint = new SolidColorPaint(SKColors.Black)
                    }
                };

                // ✅ Legend text also black
                ServiceBarChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
                ServicePieChart.LegendTextPaint = new SolidColorPaint(SKColors.Black);
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load analytics: {ex.Message}", "OK");
            }
        }
    }
}
