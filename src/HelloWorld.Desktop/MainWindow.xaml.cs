using System.Windows;
using HelloWorld.Core;

namespace HelloWorld.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        VersionText.Text = $"Version {AppVersion.Current}";
        NameBox.Focus();
    }

    private void OnGreetClick(object sender, RoutedEventArgs e)
    {
        // Same logic as the web app: both UIs share HelloWorld.Core.
        GreetingText.Text = Greeter.Greet(NameBox.Text);
    }
}
