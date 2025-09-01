using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper4.ViewModel
{
    /// <summary>
    /// Sets up and coordinates the viewmodels in the contentcontrol of view.mainwindow.
    /// </summary>
    internal class MainViewModel : BaseViewModel
    {
        private BaseViewModel _currentViewModel;
        public BaseViewModel CurrentViewModel
        {
            get => _currentViewModel;
            set
            {
                _currentViewModel = value;
                OnPropertyChanged();
            }
        }

        public MainViewModel()
        {
            // uses a lambda expression to pass a method reference to the menuviewmodel
            CurrentViewModel = new MenuViewModel(GoToGameView);
        }
        private void GoToGameView()
        {
            CurrentViewModel = new GameViewModel(GoToMenuView);
        }

        private void GoToMenuView()
        {
            CurrentViewModel = new MenuViewModel(GoToGameView);
        }

    }
}
