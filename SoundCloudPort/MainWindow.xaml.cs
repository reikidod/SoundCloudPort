using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace SoundCloudPort;

public partial class MainWindow : Window
{
    private const string CommentPlaceholder = "Комментарий на 1:08...";
    private readonly ObservableCollection<TrackItem> _tracks = new();
    private bool _isPlaying = true;
    private bool _isCommentPlaceholder = true;
    private bool _isShuffle;
    private bool _isRepeat;

    public MainWindow()
    {
        InitializeComponent();
        SeedQueue();
        QueueItems.ItemsSource = _tracks;
        Loaded += (_, _) => DrawWaveform();
    }

    private void SeedQueue()
    {
        _tracks.Add(new TrackItem(1, "Ночной трамвай по Садовому", "Кирилл Ветров  ·  48,2 тыс. просл.  ·  4 комм.", "3:34", true));
        _tracks.Add(new TrackItem(2, "Северное сияние над Ладогой", "Популярный Синтез  ·  29,4 тыс. просл.  ·  3 комм.", "3:06"));
        _tracks.Add(new TrackItem(3, "Пульс бетонных кварталов", "Техно Цех 04  ·  81,5 тыс. просл.  ·  3 комм.", "4:08"));
        _tracks.Add(new TrackItem(4, "Кассетная зима 1988", "Магнитная лента  ·  16,7 тыс. просл.  ·  2 комм.", "3:51"));
    }

    private void DrawWaveform()
    {
        if (WaveformCanvas.ActualWidth < 10)
            return;

        WaveformCanvas.Children.Clear();
        var width = WaveformCanvas.ActualWidth;
        var center = 44d;
        const double barWidth = 3.2;
        const double gap = 1.7;
        var step = barWidth + gap;
        var count = Math.Max(1, (int)(width / step));
        var progress = width * 0.325;

        for (var i = 0; i < count; i++)
        {
            var wave = Math.Abs(Math.Sin(i * 0.39) * 0.48 + Math.Sin(i * 0.117 + 1.2) * 0.31 + Math.Cos(i * 0.73) * 0.16);
            var pulse = 0.42 + 0.58 * Math.Abs(Math.Sin(i * 0.047 + 0.3));
            var height = 8 + wave * pulse * 66;
            var x = i * step;
            var rect = new Rectangle
            {
                Width = barWidth,
                Height = height,
                RadiusX = 1.1,
                RadiusY = 1.1,
                Fill = x <= progress ? new SolidColorBrush(Color.FromRgb(255, 91, 13)) : new SolidColorBrush(Color.FromRgb(91, 93, 101))
            };
            Canvas.SetLeft(rect, x);
            Canvas.SetTop(rect, center - height / 2);
            WaveformCanvas.Children.Add(rect);
        }

        var marker = new Rectangle { Width = 2, Height = 88, Fill = new SolidColorBrush(Color.FromRgb(239, 240, 242)) };
        Canvas.SetLeft(marker, progress);
        Canvas.SetTop(marker, 0);
        WaveformCanvas.Children.Add(marker);

        var elapsed = new TextBlock { Text = "1:08", Foreground = new SolidColorBrush(Color.FromRgb(255, 111, 44)), FontSize = 9 };
        Canvas.SetLeft(elapsed, 2);
        Canvas.SetTop(elapsed, 1);
        WaveformCanvas.Children.Add(elapsed);
    }

    private void WaveformCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => DrawWaveform();

    private void PlayPause_Click(object sender, RoutedEventArgs e) => TogglePlayback();

    private void TogglePlayback()
    {
        _isPlaying = !_isPlaying;
        var glyph = _isPlaying ? "Ⅱ" : "▶";
        HeaderPlayButton.Content = glyph;
        TransportPlayButton.Content = glyph;
        foreach (var track in _tracks)
            track.PlayGlyph = track.IsCurrent ? glyph : "▶";
        PageStatusTextFallback();
    }

    private void PageStatusTextFallback()
    {
        // The mockup intentionally keeps playback controls local until a permitted audio source is connected.
    }

    private void QueuePlay_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not FrameworkElement element || element.DataContext is not TrackItem selected)
            return;

        if (selected.IsCurrent)
        {
            TogglePlayback();
            return;
        }

        foreach (var track in _tracks)
        {
            track.IsCurrent = ReferenceEquals(track, selected);
            track.PlayGlyph = track.IsCurrent ? "Ⅱ" : "▶";
        }

        CurrentTrackTitle.Text = selected.Title;
        _isPlaying = true;
        HeaderPlayButton.Content = "Ⅱ";
        TransportPlayButton.Content = "Ⅱ";
        DrawWaveform();
    }

    private void QueueLike_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is TrackItem track)
            track.IsLiked = !track.IsLiked;
    }

    private void QueueMore_Click(object sender, RoutedEventArgs e)
    {
        if (sender is FrameworkElement element && element.DataContext is TrackItem track)
            MessageBox.Show(track.Title, "Информация о треке", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void HeaderLike_Click(object sender, RoutedEventArgs e)
    {
        if (_tracks.Count > 0)
            _tracks[0].IsLiked = !_tracks[0].IsLiked;
    }

    private void Shuffle_Click(object sender, RoutedEventArgs e)
    {
        _isShuffle = !_isShuffle;
        if (sender is Button button)
            button.Foreground = _isShuffle ? (Brush)FindResource("AccentBrush") : new SolidColorBrush(Color.FromRgb(197, 198, 203));
    }

    private void Repeat_Click(object sender, RoutedEventArgs e)
    {
        _isRepeat = !_isRepeat;
        if (sender is Button button)
            button.Foreground = _isRepeat ? (Brush)FindResource("AccentBrush") : new SolidColorBrush(Color.FromRgb(255, 90, 10));
    }

    private void Previous_Click(object sender, RoutedEventArgs e) => SelectRelativeTrack(-1);
    private void Next_Click(object sender, RoutedEventArgs e) => SelectRelativeTrack(1);

    private void SelectRelativeTrack(int direction)
    {
        var index = -1;
        for (var i = 0; i < _tracks.Count; i++)
            if (_tracks[i].IsCurrent) { index = i; break; }

        index = (index + direction + _tracks.Count) % _tracks.Count;
        var selected = _tracks[index];
        foreach (var track in _tracks)
        {
            track.IsCurrent = ReferenceEquals(track, selected);
            track.PlayGlyph = track.IsCurrent ? "Ⅱ" : "▶";
        }
        CurrentTrackTitle.Text = selected.Title;
        _isPlaying = true;
        HeaderPlayButton.Content = "Ⅱ";
        TransportPlayButton.Content = "Ⅱ";
    }

    private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (VolumeText is not null)
            VolumeText.Text = $"{(int)VolumeSlider.Value} %";
    }

    private void CommentBox_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (_isCommentPlaceholder && CommentBox.Text == CommentPlaceholder)
        {
            CommentBox.Clear();
            _isCommentPlaceholder = false;
        }
    }

    private void CommentBox_LostKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CommentBox.Text))
        {
            CommentBox.Text = CommentPlaceholder;
            _isCommentPlaceholder = true;
        }
    }

    private void SendComment_Click(object sender, RoutedEventArgs e)
    {
        if (_isCommentPlaceholder || string.IsNullOrWhiteSpace(CommentBox.Text))
        {
            MessageBox.Show("Напиши комментарий перед отправкой.", "SoundCloudPort", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        MessageBox.Show("Комментарий будет отправлен после подключения официального источника данных SoundCloud.", "Демонстрационный режим",
            MessageBoxButton.OK, MessageBoxImage.Information);
        CommentBox.Clear();
        _isCommentPlaceholder = false;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
            DragMove();
    }

    private void Minimize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;
    private void Maximize_Click(object sender, RoutedEventArgs e) => WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    private void Close_Click(object sender, RoutedEventArgs e) => Close();
}

public sealed class TrackItem : INotifyPropertyChanged
{
    private bool _isCurrent;
    private bool _isLiked;
    private string _playGlyph;

    public TrackItem(int number, string title, string subtitle, string duration, bool isCurrent = false)
    {
        Number = number;
        Title = title;
        Subtitle = subtitle;
        Duration = duration;
        _isCurrent = isCurrent;
        _isLiked = number == 1;
        _playGlyph = isCurrent ? "Ⅱ" : "▶";
    }

    public int Number { get; }
    public string Title { get; }
    public string Subtitle { get; }
    public string Duration { get; }
    public string DisplayTitle => $"{Number}  {Title}";
    public string PlayGlyph
    {
        get => _playGlyph;
        set
        {
            if (_playGlyph == value) return;
            _playGlyph = value;
            OnPropertyChanged();
        }
    }
    public string LikeGlyph => IsLiked ? "♥" : "♡";
    public Brush LikeColor => IsLiked ? new SolidColorBrush(Color.FromRgb(255, 91, 13)) : new SolidColorBrush(Color.FromRgb(218, 219, 222));

    public bool IsCurrent
    {
        get => _isCurrent;
        set
        {
            if (_isCurrent == value) return;
            _isCurrent = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(PlayGlyph));
        }
    }

    public bool IsLiked
    {
        get => _isLiked;
        set
        {
            if (_isLiked == value) return;
            _isLiked = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(LikeGlyph));
            OnPropertyChanged(nameof(LikeColor));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
