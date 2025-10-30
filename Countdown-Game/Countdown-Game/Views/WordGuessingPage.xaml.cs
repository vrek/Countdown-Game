using Countdown_Game.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;


namespace Countdown_Game.Views;

public sealed partial class WordGuessingPage : Page
{
    public WordGuessingPage()
    {
        InitializeComponent();
        DataContext = App.Services.GetRequiredService<WordGuessingViewModel>();
    }
    private void TextBox_KeyDown(object sender, KeyRoutedEventArgs e)
    {
        if (e.Key == VirtualKey.Enter)
        {
            if (DataContext is WordGuessingViewModel vm && vm.SubmitGuessCommand.CanExecute(null))
            {
                vm.SubmitGuessCommand.Execute(null);
            }
        }
    }

}
