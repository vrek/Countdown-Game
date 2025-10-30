using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Countdown_Game.Services;

public interface ILetterPickerService
{
    public char PickVowel();
    public char PickConsonant();
}
