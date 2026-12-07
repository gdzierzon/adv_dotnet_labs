using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;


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

            // TODO:  Get the number of words from txtNumWords



            // TODO:  Set the progress bar's Minimum to 0, its
            //        Maximum to the number of words, and its 
            //        Step to 1



            // TODO:  Create an instance of a WordGenData object
            //        and set its NumWords and FileName properties



            // TODO:  Create and start a Thread object that will run 
            //        the generateWords function

        
        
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


        // Function that generates a list of random 5-letter
        // words and writes them to a file
        private void generateWords(object data)
        {
            Random rng = new Random();

            WordGenData input = (WordGenData)data;
            StreamWriter sw = new StreamWriter(input.FileName);

            // TODO:  Add your MethodInvoker object here


            for (int i = 0; i < input.NumWords; i++)
            {
                string word = "";
                for (int letter = 0; letter < 5; letter++)
                {
                    word += getRandomChar(rng);
                }
                sw.WriteLine("{0}: {1}", i+1, word);

                // TODO:  Call your Invoke method here


                // This has been added to "slow" the thread
                // down for academic purposes
                Thread.Sleep(100);
            }

            sw.Close();
            MessageBox.Show("Done!");
        }
    }
}
