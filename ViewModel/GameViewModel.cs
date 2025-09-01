using MineSweeper4.Model;
using MineSweeper4.ViewModel.Commands;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using static System.Math;

namespace MineSweeper4.ViewModel
{
    /// <summary>
    /// viewmodel for the game, handles logic for userinput and setting up the gamegrid and scorearea.
    /// </summary>
    internal class GameViewModel : BaseViewModel
    {
        #region instance fields
        private int _gridSize = 100, _mineCount, _safeFields;
        private int _currentTime, _sideLength;
        private UniformGrid _gameGrid = new UniformGrid(), _mineGrid = new();
        private Stopwatch StopWatch { get; set; }
        private DispatcherTimer _dispatcherTimer;
        private Random _r = new Random();
        private ICommand? _clickFieldCommand = null;
        private readonly Action _goToMenuViewAction;
        #endregion
        #region properties
        public UniformGrid GameGrid 
        { 
            get 
            { 
                return _gameGrid; 
            }
            set 
            { 
                _gameGrid = value; 
                OnPropertyChanged(); 
            }
        }
        public UniformGrid MineGrid
        {
            get => _mineGrid;
            set
            {
                _mineGrid = value;
                OnPropertyChanged();
            }
        }
        public int CurrentTime
        {
            get { return _currentTime; }
            set
            {
                _currentTime = value;
                OnPropertyChanged();
            }
        }
        public int SideLength
        {
            get { return _sideLength; }
            set { _sideLength = value; }
        }

        public ICommand ClickFieldCmd => _clickFieldCommand ??= 
            new ClickFieldCommand(ClickField, CanClickField);

        public bool GameOver { get; private set; }
        #endregion
        public GameViewModel(Action goToMenuViewAction) 
        {
            SideLength = (int)Sqrt(_gridSize);
            _mineCount = _r.Next(_gridSize/10, _gridSize/5);
            _safeFields = _gridSize - _mineCount;
            _goToMenuViewAction = goToMenuViewAction;
            
            //why in the world did I pass it in as an argument???
            SetupGameGrid(GameGrid);
            
            SetupDispatcherTimer();
            
            StartTime();
        }
        private void SetupDispatcherTimer()
        {
            _dispatcherTimer = new DispatcherTimer();
            _dispatcherTimer.Tick += new EventHandler(DispatcherTimerTick);
            _dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 1, 0);
            _dispatcherTimer.Start();
        }
        void DispatcherTimerTick(object? sender, EventArgs e)
        {
            if (StopWatch.IsRunning)
            {
                TimeSpan ts = StopWatch.Elapsed;
                CurrentTime = (int)ts.TotalSeconds;
            }
        }
        private void StartTime()
        {
            StopWatch = new Stopwatch();
            StopWatch.Start();
        }
        private void SetupGameGrid(UniformGrid g)
        {
            int mc = _mineCount;
            for (int i = 0; i < _gridSize; i++)
            {
                //sets x and y for all buttons in grid
                Field f = new Field(i % SideLength, i / SideLength);

                //sets command and commandparameter for fields
                f.Command = ClickFieldCmd;
                f.CommandParameter = f;

                //needs to be remade, as currently does not ENSURE _mineCount amount of mines.
                if (_r.Next() % SideLength == 0 && mc > 0)
                {                    
                    f.IsMine = true;
                    mc--;
                }

                
                g.Children.Add(f);

            }
            //TEMPORARY solution to minecount issue
            while (mc > 0)
            {
                foreach (Field f in GameGrid.Children)
                {
                    if (!f.IsMine && _r.Next() % SideLength == 0 && mc > 0)
                    {
                        f.IsMine = true;
                        mc--;
                    }
                }
            }

            //loop to update mine neighbour count on all fields
            //using collectionIndex = y * SideLength + x we can find index of neighbours in Children collection
            foreach(Field f1 in GameGrid.Children)
            {
                if(!f1.IsMine)
                {
                    //minecounter
                    int m = 0;
                    //neighbour array
                    int[,] n = f1.Neighbours;

                    for (int i = 0; i < 8; i++)
                    {
                        //neighbours coordinates
                        int x = n[i, 0];
                        int y = n[i, 1];

                        if(x >= 0 && y >= 0 && x < SideLength && y < SideLength)
                        {
                            int cIndex = y * SideLength + x;
                            Field? f2 = GameGrid.Children[cIndex] as Field;

                            if (f2.IsMine)
                                m++;
                        }
                    }

                    f1.AdjacentMines = m;
                }
            }
        }

        private void ClickField(object commandParameter)
        {
            Field? f = commandParameter as Field;
            if (f.IsMine)
            {
                SetupMineGrid();
                _dispatcherTimer.Stop();
                //is this used for anything??
                GameOver = true;
                Lose();
            }
            else
            {
                f.IsEnabled = false;
                f.Content = f.AdjacentMines;
                if (f.AdjacentMines == 0)
                {
                    RevealNeighbours(f);
                }

                _safeFields--;
            }
            f.Clickable = false;
            if(_safeFields == 0)
            {
                Win();
            }
        }

        private void Lose()
        {
            MessageBox.Show("You lose.\nReturning to Menu.");
            GoToMenuView();
        }

        private void Win()
        {
            _dispatcherTimer.Stop();
            StopWatch.Stop();
            MessageBox.Show($"You won with a time of: {CurrentTime}");
            GoToMenuView();
        }

        private void RevealNeighbours(Field f)
        {
            //neighbour array
            int[,] n = f.Neighbours;

            for (int i = 0; i < 8; i++)
            {
                //neighbours coordinates
                int x = n[i, 0];
                int y = n[i, 1];

                if (x >= 0 && y >= 0 && x < SideLength && y < SideLength)
                {
                    int cIndex = y * SideLength + x;
                    Field? f2 = GameGrid.Children[cIndex] as Field;

                    if ( f2 != null && f2.IsEnabled )
                    { 
                        ClickField(f2); 
                    }
                }
            }
        }

        private void SetupMineGrid()
        {
            foreach(Field f1 in GameGrid.Children)
            {
                Field f2 = new Field();

                if (f1.IsMine)
                {
                    ImageBrush imageBrush = new ImageBrush();
                    BitmapImage image = new BitmapImage(new Uri(@"C:\C#\MineSweeper4\Resources\orange.png"));
                    imageBrush.ImageSource = image;
                    f2.Background = imageBrush;
                    f2.IsHitTestVisible = false;
                }
                else
                {
                    f2.Visibility = Visibility.Hidden;
                }    

                _mineGrid.Children.Add(f2);
            }
        }

        private void GoToMenuView()
        {
            _goToMenuViewAction?.Invoke();
        }

        private bool CanClickField(object commandParameter)
        {
            if (GameOver)
                return false;
            return true;
        }

    }
}
