using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace MicroWinMixology.App.Presentation.Home;

public sealed partial class HomePage : Page
{
    private Button? _selectedVibe;

    public HomePage()
    {
        this.InitializeComponent();

        // Set a default selected vibe for visual polish
        _ = this.DispatcherQueue.TryEnqueue(() => SetSelectedVibe(FocusButton));
    }

    private void OnVibeClicked(object? sender, RoutedEventArgs e)
    {
        if (sender is Button b)
        {
            SetSelectedVibe(b);
        }
    }

    private void SetSelectedVibe(Button? btn)
    {
        // Reset previous
        void Reset(Button? b)
        {
            if (b is null) return;
            b.Background = null;
            b.BorderBrush = null;
            b.Opacity = 0.95;
            b.FontWeight = Microsoft.UI.Text.FontWeights.Normal;
        }

        Reset(_selectedVibe);

        if (btn is null)
        {
            _selectedVibe = null;
            return;
        }

        // Apply selected visuals
        btn.Background = new SolidColorBrush(Color.FromArgb(255, 0x00, 0x78, 0xD7));
        btn.BorderBrush = new SolidColorBrush(Color.FromArgb(0, 0, 0, 0));
        btn.Opacity = 1.0;
        btn.FontWeight = Microsoft.UI.Text.FontWeights.SemiBold;

        _selectedVibe = btn;
    }
}
