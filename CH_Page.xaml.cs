using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using ProjectTAU.Class;
using System;
using System.Windows.Controls;

namespace ProjectTAU
{

    /// <summary>
    /// Логика взаимодействия для Page_CH.xaml
    /// </summary>
    public partial class CH_Page : Page
    {
        public PlotModel AchxModel { get; private set; }
        /// <summary>
        /// Фазо-частотная х-ка
        /// </summary>
        public PlotModel FchxModel { get; private set; }
        /// <summary>
        /// Амплитудно-фазо-частотная х-ка
        /// </summary>
        public PlotModel AfchxModel { get; private set; }
        /// <summary>
        /// Логарифмическая амплитудно-частотная х-ка
        /// </summary>
        public PlotModel LachxModel { get; private set; }
        private Work_Window _parentWindow ;
        public CH_Page(Work_Window parentWindow, Coefficients coefficients)
        {
            InitializeComponent();
            DataContext = this;
            _parentWindow = parentWindow;
            ACHX(coefficients);
            FCHX(coefficients);
            AFCHX(coefficients);
            LACHX(coefficients);
        }
        private void ACHX(Coefficients coefficients)
        {
            AchxModel = new PlotModel { Title = "АЧХ (Sqrt(Re^2+Im^2))" };
            AchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Ось X",
                Minimum = 0,
                Maximum = 20
            });

            AchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Ось Y",
                Minimum = 0,
                Maximum = 20
            });


            var lineSeries = new LineSeries
            {
                Title = "АЧХ",
                Color = OxyColors.Red,
                StrokeThickness = 2,
                MarkerType = MarkerType.None
            };

            for (double w = 0.001; w <= 1000; w += 0.1)
            {
                var realPart = coefficients.RealPart(w);
                var imagePart = coefficients.ImagePart(w);
                double y = Math.Sqrt(Math.Pow(realPart, 2) + Math.Pow(imagePart, 2));
                lineSeries.Points.Add(new DataPoint(w, y));
            }

            AchxModel.Series.Add(lineSeries);
        }

        private void FCHX(Coefficients coefficients)
        {

            FchxModel = new PlotModel { Title = "ФЧХ atan(Im/Re)" };
            FchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Ось X",
                Minimum = 0,
                Maximum = 20
            });

            FchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Ось Y",
                Minimum = -6,
                Maximum = 6
            });


            var lineSeries = new LineSeries
            {
                Title = "ФЧХ",
                Color = OxyColors.Red,
                StrokeThickness = 2,
                MarkerType = MarkerType.None
            };

            for (double w = 0.001; w <= 1000; w += 0.1)
            {
                //double shiftTaken = coefficients.GetShift(w);
                var realPart = coefficients.RealPart(w);
                var imagePart = coefficients.ImagePart(w);
                double y = Math.Atan(imagePart / realPart) /*+ shiftTaken*/;
                lineSeries.Points.Add(new DataPoint(w, y));
            }

            FchxModel.Series.Add(lineSeries);
        }

        private void AFCHX(Coefficients coefficients)
        {
            AfchxModel = new PlotModel { Title = "АФЧХ Im(Re)" };
            AfchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Ось X",
                Minimum = -1,
                Maximum = 1
            });

            AfchxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Ось Y",
                Minimum = -1,
                Maximum = 1
            });


            var lineSeries = new LineSeries
            {
                Title = "АФЧХ",
                Color = OxyColors.Red,
                StrokeThickness = 2,
                MarkerType = MarkerType.None
            };

            for (double w = 0.001; w <= 1000; w += 0.1)
            {
                var realPart = coefficients.RealPart(w);
                var imagePart = coefficients.ImagePart(w);
                lineSeries.Points.Add(new DataPoint(realPart, imagePart));
            }

            AfchxModel.Series.Add(lineSeries);
        }

        private void LACHX(Coefficients coefficients)
        {
            LachxModel = new PlotModel { Title = "ЛАЧХ" };
            LachxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Ось X",
                Minimum = 0,
                Maximum = 100
            });

            LachxModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Ось Y",
                Minimum = -120,
                Maximum = 40
            });


            var lineSeries = new LineSeries
            {
                Title = "ЛАЧХ",
                Color = OxyColors.Red,
                StrokeThickness = 2,
                MarkerType = MarkerType.None
            };

            for (double w = 0.001; w <= 1000; w += 0.1)
            {

                var realPart = coefficients.RealPart(w);
                var imagePart = coefficients.ImagePart(w);
                double y = 20 * Math.Log10(Math.Sqrt(Math.Pow(realPart, 2) + Math.Pow(imagePart, 2)));
                lineSeries.Points.Add(new DataPoint(w, y));
            }

            LachxModel.Series.Add(lineSeries);
        }

    }
}
