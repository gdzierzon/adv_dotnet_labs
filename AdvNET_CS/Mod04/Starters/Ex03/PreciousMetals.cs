using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommoditiesMarket
{
    class PreciousMetals 
    {
        public string Owner { get; set; }
        public double Value { get; private set; }
        private List<PreciousMetal> _metalArray;

        public PreciousMetals(string owner)
        {
            Owner = owner;
            Value = 0;
            _metalArray = new List<PreciousMetal>();
        }

        public void Add(PreciousMetal metal)
        {
            _metalArray.Add(metal);
            Value += metal.Value * metal.Quantity;
        }

        public PreciousMetal this[int index]
        {
            get { return _metalArray[index]; }
            set { _metalArray[index] = value; }
        }

        public int Count
        {
            get { return _metalArray.Count; }
        }

    }
}
