using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace SharedLocks
{
    class WordGenData
    {
        // TODO: Study this class.  Do you see how a StreamWriter
        //       object is referenced rather than the file name?

        public WordGenData(int numWords, StreamWriter outFile)
        {
            NumWords = numWords;
            OutputFile = outFile;
        }
        public int NumWords { get; set; }
        public StreamWriter OutputFile { get; protected set; }
    }
}
