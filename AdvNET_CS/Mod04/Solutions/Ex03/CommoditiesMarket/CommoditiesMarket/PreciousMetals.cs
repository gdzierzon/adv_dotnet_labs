using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommoditiesMarket
{
    class PreciousMetals : IEnumerable<PreciousMetal>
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
            get { return _metalArray.Count;  }
        }

        public IEnumerator<PreciousMetal> GetEnumerator()
        {
            return new PreciousMetalsEnumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        class PreciousMetalsEnumerator : IEnumerator<PreciousMetal>
        {
            PreciousMetals _theList;
            int _current;
            PreciousMetal? _curItem;

            public PreciousMetalsEnumerator(PreciousMetals list)
            {
                _theList = list;
                _current = -1;
            }

            public void Reset()
            {
                _current = -1;
                _curItem = null;
            }

            public PreciousMetal Current
            {
                get { return _curItem!; }
            }

            object IEnumerator.Current
            {
                get { return _curItem!; }
            }

            public bool MoveNext()
            {
                if (++_current >= _theList.Count)
                {
                    return false;
                }
                else
                {
                    // Set current box to next item in collection.
                    _curItem = _theList[_current];
                    return true;
               }
            }

             public void Dispose()
            {
                ;
            }

        }
    }
}
