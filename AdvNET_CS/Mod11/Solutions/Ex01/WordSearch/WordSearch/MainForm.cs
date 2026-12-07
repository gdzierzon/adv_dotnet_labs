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
        delegate int AddInvoker(object o);

        private List<string> words = new List<string>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            if (dlg.ShowDialog() == DialogResult.OK)
            {
                StreamReader? sr = null;
                try 
	            {
                    sr = new StreamReader(dlg.FileName);
                    while (!sr.EndOfStream)
                    {
                        words.Add(sr.ReadLine()!);
                    }
                    MessageBox.Show("List loaded!");
                    btnFindWords.Enabled = true;
	            }
	            finally
	            {
                    sr?.Close();
                    pBar.Value = 0;
                    pBar.Step = 1;
                    pBar.Minimum = 0;
                    pBar.Maximum = words.Count;
	            }
            }
        }

        private void btnFindWords_Click(object sender, EventArgs e)
        {
            lstWords.Items.Clear();

            List<string> firstHalf = new List<string>();
            firstHalf = words.GetRange(0, words.Count / 2);

            List<string> secondHalf = new List<string>();
            secondHalf = words.GetRange(words.Count / 2, 
                words.Count - words.Count / 2);

            Task t1 = new Task(findSecretWords, firstHalf);
            t1.Start();

            Task t2 = new Task(findSecretWords, secondHalf);
            t2.Start();
        }

        private void findSecretWords(object? data)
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

            List<string> taskWords = (List<string>)data!;

            MessageBox.Show("Checking " + taskWords.Count.ToString() + " items");
 
            AddInvoker ai = new AddInvoker(lstWords.Items.Add);
            MethodInvoker mi = new MethodInvoker(pBar.PerformStep);

            foreach (string word in taskWords)
            {
                if (secretWords.Contains(word))
                {
                    this.Invoke(ai, word);
                }
                this.Invoke(mi);
                Thread.Sleep(100);
            }
        }
    }
}
