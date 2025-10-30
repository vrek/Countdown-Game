using Countdown_Game.Models;
using Countdown_Game.Services;
using Countdown_Game.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;


namespace Countdown_Game;

public partial class App : Application
{
    private Window? _window;
    public static IServiceProvider Services { get; private set; } = null!;

    public App()
    {
        InitializeComponent();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();

        Frame frame = new();
        frame.Navigate(typeof(Views.MainMenu), args.Arguments);

        _window.Content = frame;

        Services = ConfigureServices(frame);

        _window.Activate();
    }

    private static IServiceProvider ConfigureServices(Frame frame)
    {
        ServiceCollection services = new();

        services.AddSingleton<ILetterPickerService, LetterPickerService>();
        services.AddSingleton<GameState>();
        services.AddSingleton<INavigationService>(provider => new NavigationService(frame));

        services.AddTransient<LetterSelectionViewModel>();
        services.AddTransient<WordGuessingViewModel>();
        //services.AddTransient<MainMenuViewModel>();

        return services.BuildServiceProvider();
    }
}
