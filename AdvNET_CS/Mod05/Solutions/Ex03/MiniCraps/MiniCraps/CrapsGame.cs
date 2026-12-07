using System;
using System.Collections.Generic;
using System.Text;

namespace MiniCraps
{
    public delegate void CrapsEventHandler(object sender, CrapsEventArgs e);

    public class CrapsGame
    {
        public event CrapsEventHandler? Loser;
        public event CrapsEventHandler? Winner;

        private int _point = 0;
        private Random _rng = new Random();

        public int Point
        {
            get { return _point; }
        }

        public void SetPoint()
        {
            int dice1 = _rng.Next(1, 7);  // generate a number from 1 to 6
            int dice2 = _rng.Next(1, 7);  // generate a number from 1 to 6
            int num = dice1 + dice2;

            _point = 0;
            if (num == 2 || num == 3 || num == 12)
            {
                if (Loser != null)
                    Loser?.Invoke(this, new CrapsEventArgs(num));
            }
            else if (num == 7 || num == 11)
            {
                if (Winner != null)
                    Winner?.Invoke(this, new CrapsEventArgs(num));
            }
            else
                _point = num;
        }

        public int Roll()
        {
            int dice1 = _rng.Next(1, 7);  // generate a number from 1 to 6
            int dice2 = _rng.Next(1, 7);  // generate a number from 1 to 6
            int num = dice1 + dice2;

            if (num == _point)
            {
                if (Winner != null)
                    Winner?.Invoke(this, new CrapsEventArgs(num));
            }
            else if (num == 7)
            {
                if (Loser != null)
                    Loser?.Invoke(this, new CrapsEventArgs(num));
            }
            return num;
        }

    }
}
