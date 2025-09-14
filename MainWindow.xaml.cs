using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using Ringer.Properties;

namespace WpfAlarmClock
{
    public partial class MainWindow : Window
    {
        private DateTime? alarmTime;
        private readonly DispatcherTimer timer;
        private readonly MediaPlayer mediaPlayer;
        private string? alarmSoundPath;

        public MainWindow()
        {
            InitializeComponent();

            mediaPlayer = new MediaPlayer();
            DatePicker.SelectedDate = DateTime.Today;

            // Загружаем сохранённую мелодию
            if (!string.IsNullOrEmpty(Settings.Default.AlarmSoundPath) &&
                File.Exists(Settings.Default.AlarmSoundPath))
            {
                alarmSoundPath = Settings.Default.AlarmSoundPath;
                StatusText.Text = $"Загружена мелодия: {Path.GetFileName(alarmSoundPath)}";
            }

            timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        private void SetAlarmButton_Click(object sender, RoutedEventArgs e)
        {
            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату.");
                return;
            }

            if (!DateTime.TryParseExact(TimeBox.Text, "HH:mm",
                                        CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out DateTime time))
            {
                MessageBox.Show("Введите корректное время в формате чч:мм (например, 07:30).");
                return;
            }

            alarmTime = DatePicker.SelectedDate.Value.Date
                        .AddHours(time.Hour)
                        .AddMinutes(time.Minute);

            if (alarmTime <= DateTime.Now)
            {
                MessageBox.Show("Указанное время уже прошло!");
                return;
            }

            StatusText.Text = $"Будильник установлен на {alarmTime:dd.MM.yyyy HH:mm}";
        }

        private void ChooseSoundButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Аудиофайлы (*.mp3;*.wav)|*.mp3;*.wav|Все файлы (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                alarmSoundPath = dialog.FileName;
                Settings.Default.AlarmSoundPath = alarmSoundPath;
                Settings.Default.Save();

                StatusText.Text = $"Выбрана мелодия: {Path.GetFileName(alarmSoundPath)}";
            }
        }

        private void StopSoundButton_Click(object sender, RoutedEventArgs e)
        {
            mediaPlayer.Stop();
            StatusText.Text = "Мелодия остановлена";
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            if (alarmTime.HasValue && DateTime.Now >= alarmTime.Value)
            {
                timer.Stop();

                if (!string.IsNullOrEmpty(alarmSoundPath))
                {
                    try
                    {
                        mediaPlayer.Open(new Uri(alarmSoundPath, UriKind.Absolute));
                        mediaPlayer.Play();
                    }
                    catch
                    {
                        MessageBox.Show("Ошибка при воспроизведении мелодии.");
                    }
                }
                else
                {
                    MessageBox.Show("Будильник сработал (мелодия не выбрана)!");
                }

                MessageBox.Show("Время вставать!", "Будильник");
                StatusText.Text = "Будильник сработал";
                alarmTime = null;
                timer.Start();
            }
        }
    }
}
