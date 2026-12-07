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
using System.Threading.Tasks;

namespace WordSearch
{
    public partial class MainForm : Form
    {
        // TODO:  Observe this class-level list that holds
        //        a list of words

        private List<string> words = new List<string>();


        // TODO:  Define a delegate type called AddInvoker
        //        that can refer to a method that returns an
        //        int has one parameter of type object




        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                StreamReader sr = null;
                try 
	        {
                    sr = new StreamReader(dlg.FileName);
                    while (!sr.EndOfStream)
                    {
                        words.Add(sr.ReadLine());
                    }
                    MessageBox.Show("List loaded!");
                    btnFindWords.Enabled = true;
	        }
	        finally
	        {
                    sr.Close();
                    pBar.Step = 1;
                    pBar.Minimum = 0;

                    // TODO:  Set the progress bar's Maximum property to the
                    //        number of entries in the words list



	        }
            }
        }

        private void btnFindWords_Click(object sender, EventArgs e)
        {
            lstWords.Items.Clear();

            // TODO:  Use the GetRange method to place the
            //        first half of the words list into firstHalf
            List<string> firstHalf = new List<string>();
 



            // TODO:  Use the GetRange method to place the
            //        second half of the words list into secondHalf
            List<string> secondHalf = new List<string>();
            



            // TODO:  Create a Task object and pass its constructor
            //        findSecretWords and the firstHalf list




            // TODO:  Start this task




            // TODO:  Create another Task object and pass its constructor
            //        findSecretWords and the secondHalf list




            // TODO:  Start this task
            



        }

        private void findSecretWords(object data)
        {
            string[] secretWords = {
                "AMAZE", "AZURE", "BLAZE", "BLITZ", "BOOZE",
                "CRAZY", "DAZED", "DITZY", "DIZZY", "DOOZY",
                "DOZED", "DOZES", "FIZZY", "FROZE", "FUZZY",
                "GAUZE", "GAZED", "GIZMO", "GLAZE", "GLITZ",
                "GRAZE", "HERTZ", "JAZZY", "KLUTZ", "MAZES",
                "OOZES", "OZONE", "PIZZA", "PLAZA", "PRIZE",
                "RAZOR", "RITZY", "SIZES", "TIZZY", "UNZIP",
                "WALTZ", "WOOZY", "ZEBRA", "ZEROS", "ZESTY",
                "ZILCH", "ZIPPY", "ZOMBI", "ZONES", "ZOOMS"};

            List<string> taskWords = (List<string>)data;

            MessageBox.Show("Checking " + taskWords.Count.ToString() + " items");
 

            // TODO:  Create an instance of the AddInvoker delegate type
            //        called ai and pass it lstWords.Items.Add

  

            // TODO:  Create an instance of a MethodInvoker delegate type
            //        called mi and pass it pBar.PerformStep



            foreach (string word in taskWords)
            {
                if (secretWords.Contains(word))
                {
                    // TODO:  Use the ai delegate to add the variable
                    //        word to the listbox



                }

                // TODO:  Use the mi delegate to move the progress bar




                Thread.Sleep(100);
            }
        }
    }
}
