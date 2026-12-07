using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace SharedLocks
{

    public partial class MainForm : Form
    {

        // TODO:  Define an integer variable called threadNum
        //        and initialize it to zero



        // TODO:  Define a StreamWriter object called outFile
        //        and initialize it to null



        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // TODO:  Instantiate the StreamWriter object and
            //        pass it a file name



            pBar.Minimum = 0;
            pBar.Maximum = 0;
            pBar.Value = 0;
            pBar.Step = 1;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // TODO:  Close the StreamWriter object



        }
        
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int numWords = Convert.ToInt32(txtNumWords.Text);

            // TODO:  Increment the progress bar's Maximum property by the
            //        number of words you are about to create
 



            // TODO:  Create a WordGenData object named data and pass its 
            //        constructor the number of words and outFile object




            ParameterizedThreadStart pts = new ParameterizedThreadStart(generateWords);
            Thread t = new Thread(pts);

            // TODO:  Increment the threadNum variable



            // TODO:  Set the thread's Name property to a string version of
            //        the threadNum variable



            t.Start(data);
        }

        // Function that generates a list of random 5-letter
        // words and writes them to a file
        private void generateWords(object data)
        {
            Random rng = new Random();

            WordGenData input = (WordGenData)data;
            StreamWriter sw = input.OutputFile;

            MethodInvoker mi = new MethodInvoker(pBar.PerformStep);

            for (int i = 0; i < input.NumWords; i++)
            {
                string word = "";
                for (int letter = 0; letter < 5; letter++)
                {
                    word += getRandomChar(rng);
                }
                
		// TODO:  Threads may not try to simultaneously write to
                //        your output file so surround the following code
                //        with a call to Monitor.Enter(sw) and 
                //        Monitor.Exit(sw).  Remember you should put your
                //        call to Exit in a finally block

                sw.WriteLine("Thread {0} Word {1}: {2}", Thread.CurrentThread.Name,i + 1, word);
               

                try
                {
                    this.Invoke(mi);
                }
                catch
                {
                }

                // This has been added to "slow" the thread
                // down for academic purposes
                Thread.Sleep(100);
            }

            // TODO:  Modify thos call to Show to display the current thread's
            //        name as the titlebar text

            MessageBox.Show("Done!");
        }

        // Function that generates a random character
        private char getRandomChar(Random rng)
        {
            char[] letters = {'A', 'B', 'C', 'D', 'E', 'F',
                              'G', 'H', 'I', 'J', 'K', 'L',
                              'M', 'N', 'O', 'P', 'Q', 'R', 
                              'S', 'T', 'U', 'V', 'W', 'X', 
                              'Y', 'Z' };
            int index = rng.Next(0, 26);
            return letters[index];
        }
    }
}
