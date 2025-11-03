using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private int _teller = 0;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void GroetBtn_Click(object sender, RoutedEventArgs e)
        {
            var naam = string.IsNullOrWhiteSpace(NaamBox.Text) ? "wereld" : NaamBox.Text.Trim();
            Output.Text = $"Hallo, {naam}! 👋 Welkom in je eerste WPF-app.";
        }

        private void TellerBtn_Click(object sender, RoutedEventArgs e)
        {
            _teller++;
            TellerText.Text = _teller.ToString();
        }
    }
}
