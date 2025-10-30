using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Countdown_Game.Services;

public class LetterPickerService : ILetterPickerService
{
    private static readonly char[] Vowels = ['A', 'E', 'I', 'O', 'U'];
    private static readonly char[] Consonants = "BCDFGHJKLMNPQRSTVWXYZ".ToCharArray();
    private readonly Random _rand = new();

    public char PickVowel() => Vowels[_rand.Next(Vowels.Length)];
    public char PickConsonant() => Consonants[_rand.Next(Consonants.Length)];
}
