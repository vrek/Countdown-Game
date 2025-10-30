using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Countdown_Game.Models;
using Countdown_Game.Services;
using Countdown_Game.Views;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace Countdown_Game.ViewModels;

public partial class LetterSelectionViewModel(ILetterPickerService picker, INavigationService nav, GameState gameState) : ObservableObject
{
    private readonly ILetterPickerService _picker = picker;
    private readonly INavigationService _nav = nav;
    private readonly GameState _gameState = gameState;

    private int _vowelCount;
    public int VowelCount
    {
        get => _vowelCount;
        set => SetProperty(ref _vowelCount, value);
    }

    private int _consonantCount;
    public int ConsonantCount
    {
        get => _consonantCount;
        set => SetProperty(ref _consonantCount, value);
    }


    public ObservableCollection<char> SelectedLetters => _gameState.SelectedLetters;


    [RelayCommand(CanExecute = nameof(CanPickVowel))]
    private void PickVowel()
    {
        char letter = _picker.PickVowel();
        SelectedLetters.Add(letter);
        VowelCount++;
        RefreshButtonStates();
        CheckCompletion();
    }

    [RelayCommand(CanExecute = nameof(CanPickConsonant))]
    private void PickConsonant()
    {
        char letter = _picker.PickConsonant();
        SelectedLetters.Add(letter);
        ConsonantCount++;
        RefreshButtonStates();
        CheckCompletion();
    }

    private void CheckCompletion()
    {
        int vowels = SelectedLetters.Count(c => "AEIOU".Contains(c));
        int consonants = SelectedLetters.Count(c => !"AEIOU".Contains(c));
        if (SelectedLetters.Count == 9)
        {
            _nav.NavigateTo(typeof(WordGuessingPage));
        }
    }

    public bool CanPickVowel => SelectedLetters.Count < 9 && VowelCount < 4;
    public bool CanPickConsonant => SelectedLetters.Count < 9 && ConsonantCount < 5;

    private void RefreshButtonStates()
    {
        OnPropertyChanged(nameof(CanPickVowel));
        OnPropertyChanged(nameof(CanPickConsonant));
        PickVowelCommand.NotifyCanExecuteChanged();
        PickConsonantCommand.NotifyCanExecuteChanged();
    }


}
