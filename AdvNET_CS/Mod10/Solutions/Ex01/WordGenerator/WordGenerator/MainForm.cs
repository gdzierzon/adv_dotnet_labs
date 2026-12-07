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

namespace WordGenerator
{

    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }


        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int numWords = Convert.ToInt32(txtNumWords.Text);

            pBar.Minimum = 0;
            pBar.Maximum = numWords;
            pBar.Step = 1;

            WordGenData data = new WordGenData(numWords, @"c:\AdvNET_CS\words.txt");

            ParameterizedThreadStart pts = new ParameterizedThreadStart(generateWords);
            Thread t = new Thread(pts);
            t.Start(data);
        }

        // Function that generates a list of random 5-letter
        // words and writes them to a file
        private void generateWords(object? data)
        {
            Random rng = new Random();

            WordGenData input = (WordGenData)data!;
            StreamWriter sw = new StreamWriter(input.FileName);

            MethodInvoker mi = new MethodInvoker(pBar.PerformStep);

            for (int i = 0; i < input.NumWords; i++)
            {
                string word = "";
                for (int letter = 0; letter < 5; letter++)
                {
                    word += getRandomChar(rng);
                }
                sw.WriteLine("{0}: {1}", i + 1, word);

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

            sw.Close();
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
