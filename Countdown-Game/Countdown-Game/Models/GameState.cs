using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Countdown_Game.Models;

public class GameState
{
    public ObservableCollection<char> SelectedLetters { get; set; } = [];
    public ObservableCollection<string> GuessedWords { get; set; } = [];
    public string? FinalWord { get; set; }
    public int? FinalWordLength { get; set; }
    public int Score { get; set; }
    public bool IsComplete => SelectedLetters.Count == 9;
    public int WordGuessDurationSeconds { get; set; } = 30;
}
