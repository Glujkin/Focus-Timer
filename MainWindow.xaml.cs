using System;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Controls;

namespace FocusTimer
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer _timer = new();
        private int _secondsLeft;

        public MainWindow()
        {
            InitializeComponent();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += Timer_Tick;
            ResetTimer();
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            _secondsLeft--;
            int m = _secondsLeft / 60;
            int s = _secondsLeft % 60;
            TimeText.Text = $"{m:00}:{s:00}";
            if (_secondsLeft <= 0)
            {
                _timer.Stop();
                MessageBox.Show("Время вышло!");
            }
        }

        private void Start_Click(object sender, RoutedEventArgs e)
        {
            _timer.Start();
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            _timer.Stop();
            ResetTimer();
        }

        private void ResetTimer()
        {
            var cbItem = TimeSelect.SelectedItem as ComboBoxItem;
            int minutes = cbItem is null ? 25 : int.Parse(cbItem.Content.ToString()!);
            _secondsLeft = minutes * 60;
            TimeText.Text = $"{minutes:00}:00";
        }
    }
}
