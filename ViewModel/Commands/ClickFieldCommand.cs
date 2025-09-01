using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper4.ViewModel.Commands
{
    /// <summary>
    /// Class representing the command to fire when clicking on a Model.Field
    /// </summary>
    internal class ClickFieldCommand : BaseCommand
    {
        public ClickFieldCommand(Action<object> executeAction, Func<object, bool> canExecuteAction)
            : base(executeAction, canExecuteAction)
        { }
    }
}
