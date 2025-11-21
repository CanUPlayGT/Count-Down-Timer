using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Diagnostics;

namespace Count_Down_Timer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        TimeSpan _duration = new TimeSpan();
        public TimeSpan Duration { get { return _duration; } set { _duration = value; mainTextBox.Text = value.ToString(); }  }
        DispatcherTimer Timer;
        public MainWindow()
        {
            InitializeComponent();
            mainTextBox.Text = Duration.ToString();
            Timer = new DispatcherTimer();
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += OnTimerTicked;
        }

        void StartTimer(object? sender, RoutedEventArgs e)
        {
            if (TimeSpan.TryParse(mainTextBox.Text, out TimeSpan result))
            {
                Duration = result;
            }
            if (Duration != TimeSpan.Zero)
            {
                Timer.Start();
            }
        }
        void IncrementTimer(object? sender, RoutedEventArgs e)
        {
            Duration += TimeSpan.FromMinutes(1);
        }
        void StopTimer(object? sender, RoutedEventArgs e)
        {
            Timer.Stop();
            Duration = TimeSpan.Zero;
        }
        void PauseTimer(object? sender, RoutedEventArgs e)
        {
            Timer.Stop();
        }
        void ContinueTimer(object? sender, RoutedEventArgs e)
        {
            Timer.Stop();
        }
        
        void OnTimerTicked(object? sender, EventArgs e)
        {
            Duration -= TimeSpan.FromSeconds(1);
            mainTextBox.Text = Duration.ToString();
            if(Duration < TimeSpan.Zero)
            {
                Timer.Stop();
            }
        }

    }
}