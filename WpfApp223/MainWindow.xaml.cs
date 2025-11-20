using System.Windows;
using System.Windows.Controls;

namespace FractalApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            mainFrame.Navigate(new FractalTreePage());
        }

        private void btnFractal1_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.Navigate(new FractalTreePage());
        }

        private void btnFractal2_Click(object sender, RoutedEventArgs e)
        {
            mainFrame.Navigate(new SnowflakePage());
        }
    }
}