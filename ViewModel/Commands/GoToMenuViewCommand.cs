using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper4.ViewModel.Commands
{
    internal class GoToMenuViewCommand : BaseCommand
    {
        public GoToMenuViewCommand(Action<object> executeAction, Func<object, bool> canExecuteAction)
            : base(executeAction, canExecuteAction)
        { }
    }
}
