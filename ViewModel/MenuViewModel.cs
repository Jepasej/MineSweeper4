using MineSweeper4.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using MineSweeper4.ViewModel.Commands;

namespace MineSweeper4.ViewModel
{
    /// <summary>
    /// VM for menu screen. Defines the way to go to the gameview through a command using lambda expression
    /// and nullcoalescing operator.
    /// </summary>
    internal class MenuViewModel : BaseViewModel
    {
        private ICommand _goToGameViewCmd;
        private readonly Action _goToGameViewAction;

        public ICommand GoToGameViewCmd
        {
            get => _goToGameViewCmd ??= new GoToGameViewCommand(GoToGameView, CanGoToGameView);
        }

        public MenuViewModel(Action goToGameViewAction)
        {
            _goToGameViewAction = goToGameViewAction;
            
        }
        private void GoToGameView(object commandParameter)
        {
            _goToGameViewAction?.Invoke();
        }

        private bool CanGoToGameView(object commandParameter)
        {
            return true;
        }
    }
}
