using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FractalApp
{
    public partial class FractalTreePage : Page
    {
        public FractalTreePage()
        {
            InitializeComponent();
            Loaded += (s, e) => DrawFractal();
            SizeChanged += Page_SizeChanged;
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            DrawFractal();
        }

        private void DrawFractal()
        {
            fractalCanvas.Children.Clear();

            if (int.TryParse(txtDepth.Text, out int depth) &&
                double.TryParse(txtAngle.Text, out double angle) &&
                double.TryParse(txtLength.Text, out double length))
            {
                Point startPoint = new Point(fractalCanvas.ActualWidth / 2,
                                           fractalCanvas.ActualHeight - 50);

                DrawTree(startPoint, -90, length, depth, angle, Brushes.Brown);
            }
        }

        private void DrawTree(Point startPoint, double angle, double length,
                            int depth, double branchAngle, Brush brush)
        {
            if (depth == 0) return;

            double angleRad = angle * Math.PI / 180;
            Point endPoint = new Point(
                startPoint.X + length * Math.Cos(angleRad),
                startPoint.Y + length * Math.Sin(angleRad)
            );

            Line line = new Line
            {
                X1 = startPoint.X,
                Y1 = startPoint.Y,
                X2 = endPoint.X,
                Y2 = endPoint.Y,
                Stroke = brush,
                StrokeThickness = depth * 0.5
            };
            fractalCanvas.Children.Add(line);

            DrawTree(endPoint, angle - branchAngle, length * 0.7,
                    depth - 1, branchAngle, Brushes.Green);
            DrawTree(endPoint, angle + branchAngle, length * 0.7,
                    depth - 1, branchAngle, Brushes.Green);
        }

        private void Page_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawFractal();
        }
    }
}