using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace WordGenerator
{
    class WordGenData
    {
        public WordGenData(int numWords, string fileName)
        {
            NumWords = numWords;
            FileName = fileName;
        }
        public int NumWords { get; set; }
        public string FileName { get; set; }
    }
}
