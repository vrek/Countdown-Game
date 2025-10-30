using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countdown_Game.Models;
using Microsoft.UI.Xaml;
using System;
using System.Collections.ObjectModel;

namespace Countdown_Game.ViewModels;

public partial class WordGuessingViewModel : ObservableObject
{
    private readonly GameState _gameState;
    private DispatcherTimer _timer;
    private int _secondsRemaining;
    public int SecondsRemaining
    {
        get => _secondsRemaining;
        set => SetProperty(ref _secondsRemaining, value);
    }

    private bool _isTimerActive;
    public bool IsTimerActive
    {
        get => _isTimerActive;
        set => SetProperty(ref _isTimerActive, value);
    }

    private string? _finalWordLength;
    public string? FinalWordLength
    {
        get => _finalWordLength;
        set => SetProperty(ref _finalWordLength, value);
    }

    private string? _finalWord;
    public string? FinalWord
    {
        get => _finalWord;
        set => SetProperty(ref _finalWord, value);
    }

    private string? _currentGuess;
    public string? CurrentGuess
    {
        get => _currentGuess;
        set => SetProperty(ref _currentGuess, value);
    }

    public ObservableCollection<char> SelectedLetters => _gameState.SelectedLetters;
    public ObservableCollection<string> GuessedWords => _gameState.GuessedWords;

    public WordGuessingViewModel(GameState gameState)
    {
        _gameState = gameState;
        SecondsRemaining = _gameState.WordGuessDurationSeconds;
        IsTimerActive = true;
        StartCountdown();
    }

    [RelayCommand(CanExecute = nameof(IsTimerActive))]
    private void SubmitGuess()
    {
        if (!string.IsNullOrWhiteSpace(_currentGuess))
        {
            GuessedWords.Add(_currentGuess.ToUpperInvariant());
            _currentGuess = string.Empty;
        }
    }

    [RelayCommand]
    private void SubmitFinalWord()
    {
        if (!string.IsNullOrWhiteSpace(_finalWord) && int.TryParse(_finalWordLength, out int length))
        {
            _gameState.FinalWord = _finalWord;
            _gameState.FinalWordLength = length;
            // You could navigate to a scoring page here
        }
    }
    private void StartCountdown()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };
        _timer.Tick += (s, e) =>
        {
            if (SecondsRemaining > 0)
            {
                SecondsRemaining--;
            }
            else
            {
                _timer.Stop();
                IsTimerActive = false;
            }
        };

        _timer.Start();
    }

}