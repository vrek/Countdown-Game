using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Countdown_Game.Services;

public class NavigationService(Frame frame) : INavigationService
{
    private readonly Frame _frame = frame;

    public void NavigateTo(Type pageType, object parameter = null)
    {
        _frame.Navigate(pageType, parameter);
    }
}

