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
using System.ComponentModel;
using System.Security.Cryptography.X509Certificates;

namespace Count_Down_Timer
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public enum TimerState : byte
    {
        Idle = 0,
        Running = 1,
        Paused = 2,
        Ringing = 3
    }

    
    public partial class MainWindow : Window, INotifyPropertyChanged
    {


        TimerState _state;
        MediaPlayer mediaPlayer = new();
        public TimerState State { 
            get { return _state; }
            set
            {
                if(value != _state)
                {
                    _state = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(State)));
                }
            }
        }

        Timer timer = new();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = this;
            State = TimerState.Idle;
            timer.PropertyChanged += Timer_OnPropertyChanged;
        }

        public void Click_StartButton(object? sender, RoutedEventArgs e)
        {
            if (TimeSpan.TryParse(mainTextBox.Text, out TimeSpan result))
            {
                if (result > TimeSpan.Zero)
                {
                    timer.Duration = result;
                    timer.StartTimer();
                    State = TimerState.Running;
                }
            }
        }
        public void Click_ResetButton(object? sender, RoutedEventArgs e)
        {
            timer.ResetTimer();
            State = TimerState.Idle;
        }
        public void Click_ContinueButton(object? sender, RoutedEventArgs e)
        {
            timer.ContinueTimer();
            State = TimerState.Running;
        }
        public void Click_PauseButton(object? sender, RoutedEventArgs e)
        {
            timer.PauseTimer();
            State = TimerState.Paused;
        }
        public void Click_IncrementButton(object? sender, RoutedEventArgs e)
        {
            timer.IncrementTimer();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void Timer_OnPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if(e.PropertyName == nameof(timer.ElapsedTime))
            {
                mainTextBox.Text = timer.ElapsedTime.ToString();
            }
            if(e.PropertyName == nameof(timer.IsRinging))
            {
                if (timer.IsRinging)
                {
                    State = TimerState.Ringing;
                    Uri uri = new Uri(System.IO.Directory.GetCurrentDirectory() + @"\Sound\notification.mp3", UriKind.Absolute);
                    mediaPlayer.Open(uri);
                    mediaPlayer.Play();
                }
                else
                {
                    State = TimerState.Idle;
                }
            }
        }
    }


    public class Timer : INotifyPropertyChanged
    {
        // To set the duration of the timer, use Duration property
        TimeSpan _duration = new();
        public TimeSpan Duration { get { return _duration; } set { _duration = value; ElapsedTime = value; } }


        // elapsedTime is used internally so it can only return the value
        TimeSpan _elapsedTime = new();
        public TimeSpan ElapsedTime { 
            get { return _elapsedTime; } 
            private set
            {
                if(_elapsedTime != value)
                {
                    _elapsedTime = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ElapsedTime)));
                }
            }
        }

        DispatcherTimer timer = new();

        public event PropertyChangedEventHandler? PropertyChanged;

        public Timer()
        {
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += OnTimerTicked;
        }

        bool _isRinging = false;
        //If timer has been started, use this property to see if the timer has finished.
        //The timer can only be reset once it's ringing
        public bool IsRinging{ 
            get{ return _isRinging; }
            private set 
            {
                if(_isRinging != value)
                {
                    _isRinging = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsRinging)));
                }
            }

        }

        bool _isPaused = false;
        public bool IsPaused { get{ return _isPaused; }  }
        public void StartTimer()
        {
            if (ElapsedTime != TimeSpan.Zero || !_isRinging)
            {
                timer.Start();
            }
        }
        public void IncrementTimer()
        {
            if (!_isRinging)
            {
                ElapsedTime += TimeSpan.FromMinutes(1);
            }
        }
        public void ResetTimer()
        {
            timer.Stop();
            ElapsedTime = Duration;
            IsRinging = false;
        }
        public void PauseTimer()
        {
            timer.Stop();
            _isPaused = true;
        }
        public void ContinueTimer()
        {
            StartTimer();
            _isPaused = false;
        }

        void OnTimerTicked(object? sender, EventArgs e)
        {
            ElapsedTime -= TimeSpan.FromSeconds(1);
            if (ElapsedTime <= TimeSpan.Zero)
            {
                timer.Stop();
                IsRinging = true;
            }
        }

    }
}