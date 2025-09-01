using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace MineSweeper4.Model
{
    internal class Field : Button
    {
        private int _x;
        public int X
        {
            get { return _x; }
            set { _x = value; }
        }

        private int _y;
        public int Y
        {
            get { return _y; }
            set { _y = value; }
        }

        private bool _isMine;
        public bool IsMine
        {
            get { return _isMine; }
            set { _isMine = value; }
        }

        private bool _disabled;
        public bool Disabled
        {
            get { return _disabled; }
            set { _disabled = value; }
        }
        private int[,] _neighbours;
        public int[,] Neighbours
        {
            get { return _neighbours; }
            set { _neighbours = value; }
        }
        private int _adjacentMines;
        public int AdjacentMines{ get; set; }
        private bool _clickable = true;
        public bool Clickable
        {
            get
            {
                return _clickable;
            }
            set
            {
                _clickable = value;
            }
        }
        public Field(int x, int y)
        {
            this.X = x;
            this.Y = y;

            Neighbours = new int[,] 
            {
                { x-1 , y+1 },
                { x ,   y+1 },
                { x+1 , y+1 },
                { x-1 , y   },
                { x+1 , y   },
                { x-1 , y-1 },
                { x   , y-1 },
                { x+1 , y-1 }
            };
        }
        public Field()
        { }
    }
}
