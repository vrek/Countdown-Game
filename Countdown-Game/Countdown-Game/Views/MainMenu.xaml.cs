using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace Countdown_Game.Views;

public sealed partial class MainMenu : Page
{
    public MainMenu()
    {
        InitializeComponent();
    }

    private void QuitButton_Click(object sender, RoutedEventArgs e)
    {
        App.Current.Exit();
    }

    private void PlayLetters_Click(object sender, RoutedEventArgs e)
    {
        Frame.Navigate(typeof(LetterSelectionPage));
    }
}
