using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace FractalApp
{
    public partial class SnowflakePage : Page
    {
        public SnowflakePage()
        {
            InitializeComponent();
            Loaded += (s, e) => DrawSnowflake();
            SizeChanged += Page_SizeChanged;
        }

        private void BtnDraw_Click(object sender, RoutedEventArgs e)
        {
            DrawSnowflake();
        }

        private void DrawSnowflake()
        {
            snowflakeCanvas.Children.Clear();

            if (int.TryParse(txtIterations.Text, out int iterations))
            {
                double centerX = snowflakeCanvas.ActualWidth / 2;
                double centerY = snowflakeCanvas.ActualHeight / 2;
                double size = Math.Min(centerX, centerY) * 0.8;

                Point p1 = new Point(centerX, centerY - size);
                Point p2 = new Point(centerX - size * Math.Cos(Math.PI / 6),
                                   centerY + size * Math.Sin(Math.PI / 6));
                Point p3 = new Point(centerX + size * Math.Cos(Math.PI / 6),
                                   centerY + size * Math.Sin(Math.PI / 6));

                DrawKochCurve(p1, p2, iterations);
                DrawKochCurve(p2, p3, iterations);
                DrawKochCurve(p3, p1, iterations);
            }
        }

        private void DrawKochCurve(Point p1, Point p2, int iterations)
        {
            if (iterations == 0)
            {
                DrawLine(p1, p2);
                return;
            }

            Point pA = new Point(
                p1.X + (p2.X - p1.X) / 3,
                p1.Y + (p2.Y - p1.Y) / 3
            );

            Point pC = new Point(
                p1.X + 2 * (p2.X - p1.X) / 3,
                p1.Y + 2 * (p2.Y - p1.Y) / 3
            );

            double angle = Math.Atan2(pC.Y - pA.Y, pC.X - pA.X) - Math.PI / 3;
            double length = Math.Sqrt(Math.Pow(pC.X - pA.X, 2) + Math.Pow(pC.Y - pA.Y, 2));

            Point pB = new Point(
                pA.X + length * Math.Cos(angle),
                pA.Y + length * Math.Sin(angle)
            );

            DrawKochCurve(p1, pA, iterations - 1);
            DrawKochCurve(pA, pB, iterations - 1);
            DrawKochCurve(pB, pC, iterations - 1);
            DrawKochCurve(pC, p2, iterations - 1);
        }

        private void DrawLine(Point p1, Point p2)
        {
            Line line = new Line
            {
                X1 = p1.X,
                Y1 = p1.Y,
                X2 = p2.X,
                Y2 = p2.Y,
                Stroke = Brushes.DarkBlue,
                StrokeThickness = 1
            };
            snowflakeCanvas.Children.Add(line);
        }

        private void Page_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            DrawSnowflake();
        }
    }
}