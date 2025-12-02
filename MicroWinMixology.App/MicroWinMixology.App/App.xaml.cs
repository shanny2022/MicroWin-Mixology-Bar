using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

using MicroWinMixology.App.Presentation.Home;

namespace MicroWinMixology.App;

public sealed partial class App : Application
{
    public App()
    {
        this.InitializeComponent();

        // Log unhandled exceptions to the browser console to aid debugging on WASM
        this.UnhandledException += OnAppUnhandledException;
    }

    private void OnAppUnhandledException(object? sender, Microsoft.UI.Xaml.UnhandledExceptionEventArgs e)
    {
        try
        {
            // Write to console.error in the browser
            System.Console.Error.WriteLine($"Unhandled exception: {e.Exception}");
        }
        catch { }
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        try
        {
            // Create the main window
            var window = new Window();

            // Set HomePage as the root content
            window.Content = new HomePage();

            // Show the window
            window.Activate();
        }
        catch (Exception ex)
        {
            // Ensure any startup exceptions are visible in the browser console
            try { System.Console.Error.WriteLine($"Startup exception: {ex}"); } catch { }
            throw;
        }
    }
}
