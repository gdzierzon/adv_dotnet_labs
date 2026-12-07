using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace SharedLocks
{
    class WordGenData
    {
        public WordGenData(int numWords, StreamWriter outFile)
        {
            NumWords = numWords;
            OutputFile = outFile;
        }
        public int NumWords { get; set; }
        public StreamWriter OutputFile { get; protected set; }
    }
}
