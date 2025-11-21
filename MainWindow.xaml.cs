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
        TimeSpan duration = new TimeSpan(0, 1, 0);
        TimeSpan elapsedTime = new TimeSpan();
        TimeSpan countDown = new TimeSpan();
        public MainWindow()
        {
            InitializeComponent();
            mainLabel.Content = duration;
            DispatcherTimer Timer = new DispatcherTimer();
            Timer.Interval = TimeSpan.FromSeconds(1);
            Timer.Tick += OnTimerTicked;
            Timer.Start();
        }
        
        void OnTimerTicked(object? sender, EventArgs e)
        {
            duration -= TimeSpan.FromSeconds(1);
            mainLabel.Content = duration;
        }
    }
}