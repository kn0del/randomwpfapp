using System;
using System.Windows;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using OxyPlot.Legends;

namespace plottingapp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            // Read input values
            double annualReturn = double.Parse(AnnualReturnTextBox.Text) / 100.0;
            double startingCapital = double.Parse(StartingCapitalTextBox.Text);
            double annualInflation = double.Parse(InflationTextBox.Text) / 100.0;
            double targetAmount = double.Parse(TargetTextBox.Text);
            double monthlyContribution = double.Parse(MonthlyContributionTextBox.Text);
            int years = int.Parse(YearsTextBox.Text);

            // Create series
            var initialCapitalSeries = new LineSeries { Title = "Initial Capital", Color = OxyColors.Blue };
            var monthlyContributionSeries = new LineSeries { Title = "Monthly Contribution Needed", Color = OxyColors.Green };
            var targetSeries = new LineSeries { Title = "Target", Color = OxyColors.Red };
            var totalMoneySeries = new LineSeries { Title = "Total Money", Color = OxyColors.Orange };

            double currentCapital = startingCapital;
            double currentMonthlyContribution = monthlyContribution;
            double currentTarget = targetAmount;
            double totalMoney = startingCapital;

            for (int year = 0; year <= years; year++)
            {
                // Plot values for this year
                initialCapitalSeries.Points.Add(new DataPoint(year, currentCapital));
                monthlyContributionSeries.Points.Add(new DataPoint(year, currentMonthlyContribution));
                targetSeries.Points.Add(new DataPoint(year, currentTarget));
                totalMoneySeries.Points.Add(new DataPoint(year, totalMoney));

                // Compound capital and total money for the year
                currentCapital *= (1 + annualReturn);
                totalMoney = totalMoney * (1 + annualReturn) + currentMonthlyContribution * 12;

                // Increase monthly contribution and target by inflation
                currentMonthlyContribution *= (1 + annualInflation);
                currentTarget *= (1 + annualInflation);
            }

            // Create plot model
            var plotModel = new PlotModel { Title = "Investment Projection" };

            // Add series
            plotModel.Series.Add(initialCapitalSeries);
            plotModel.Series.Add(monthlyContributionSeries);
            plotModel.Series.Add(targetSeries);
            plotModel.Series.Add(totalMoneySeries);

            // Add legend
            plotModel.Legends.Add(new Legend
            {
                LegendPlacement = LegendPlacement.Outside,
                LegendPosition = LegendPosition.TopRight,
                LegendOrientation = LegendOrientation.Vertical,
                LegendBorderThickness = 0
            });

            // Set axes
            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Years",
                Minimum = 0,
                Maximum = years
            });

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Money",
                StringFormat = "N0", // format with commas instead of scientific notation
                Minimum = 0
            });

            // Assign plot to view
            InvestmentPlot.Model = plotModel;
        }
    }
}
