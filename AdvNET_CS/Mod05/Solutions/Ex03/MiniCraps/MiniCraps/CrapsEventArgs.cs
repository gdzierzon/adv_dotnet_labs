using System;
using System.Collections.Generic;
using System.Text;

namespace MiniCraps
{
    public class CrapsEventArgs : EventArgs
    {
        private int numberRolled = 0;

        public CrapsEventArgs(int numberRolled)
        {
            this.numberRolled = numberRolled;
        }

        public int NumberRolled
        {
            get { return numberRolled; }
        }
    }
}
