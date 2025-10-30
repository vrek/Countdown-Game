using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Extensions.DependencyInjection;
using Countdown_Game.ViewModels;

namespace Countdown_Game.Views;
public sealed partial class LetterSelectionPage : Page
{
    public LetterSelectionPage()
    {

        // Resolve viewmodel from the app DI container (registered in App)
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<LetterSelectionViewModel>();
    }
}
