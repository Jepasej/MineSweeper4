using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper4.ViewModel.Commands
{
    /// <summary>
    /// Represents a command that navigates to the game view when executed.
    /// Okay but in what world is this class different from the ClickFieldCommand??? 
    /// They do essentially the same, the name is just different like wtf.
    /// </summary>  
    class GoToGameViewCommand :BaseCommand
    {
        public GoToGameViewCommand(Action<object> executeAction, Func<object, bool> canExecuteAction) 
            : base(executeAction, canExecuteAction) 
        {}
    }
}
