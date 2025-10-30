using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Countdown_Game
{
    public partial class App : Application
    {
        private Window? _window;

        public App()
        {
            InitializeComponent();
        }

        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            // Create a Window (required for WinUI 3 desktop apps)
            _window = new Window();

            // Host your Page inside a Frame and navigate to it
            var frame = new Frame();
            frame.Navigate(typeof(MainPage), args.Arguments);

            _window.Content = frame;
            _window.Activate();
        }
    }
}