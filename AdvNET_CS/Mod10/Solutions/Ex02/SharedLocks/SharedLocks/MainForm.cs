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
        private int threadNum = 0;
        private StreamWriter? outFile = null;

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            outFile = new StreamWriter(@"c:\AdvNET_CS\Words.txt");

            pBar.Minimum = 0;
            pBar.Maximum = 0;
            pBar.Value = 0;
            pBar.Step = 1;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            outFile?.Close();
        }
        
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            int numWords = Convert.ToInt32(txtNumWords.Text);

            pBar.Maximum += numWords;

            WordGenData data = new WordGenData(numWords, outFile!);

            ParameterizedThreadStart pts = new ParameterizedThreadStart(generateWords);
            Thread t = new Thread(pts);
            t.Name = (++threadNum).ToString();
            t.Start(data);
        }

        // Function that generates a list of random 5-letter
        // words and writes them to a file
        private void generateWords(object? data)
        {
            Random rng = new Random();

            WordGenData input = (WordGenData)data!;
            StreamWriter sw = input.OutputFile;

            MethodInvoker mi = new MethodInvoker(pBar.PerformStep);

            for (int i = 0; i < input.NumWords; i++)
            {
                string word = "";
                for (int letter = 0; letter < 5; letter++)
                {
                    word += getRandomChar(rng);
                }

                try
                {
                    Monitor.Enter(sw);
                    try
                    {
                        sw.WriteLine("Thread {0} Word {1}: {2}", Thread.CurrentThread.Name, i + 1, word);
                    }
                    catch (Exception)
                    {
                        sw.Close();
                        return;
                    }
                }
                finally
                {
                    Monitor.Exit(sw);
                }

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

            MessageBox.Show("Done!", "Message from Thread #" + Thread.CurrentThread.Name);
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
