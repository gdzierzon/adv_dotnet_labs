using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClassicBooksUI.ServiceReference1;

namespace ClassicBooksUI
{
    public partial class MainForm : Form
    {
        List<TextBox> textBoxes;
        public MainForm()
        {
            InitializeComponent();
            textBoxes = new List<TextBox>() { txtBook1, txtBook2, txtBook3, txtBook4, txtBook5 };
        }

        private async void btnGetBooks_Click(object sender, EventArgs e)
        {
            BookServiceClient client = new BookServiceClient();
            foreach (var box in textBoxes)
            {
                Task<string> task = Task.Factory.StartNew<string>(() =>
                {
                    Book book = client.GetRandomBook();
                    return book.Title + ", by " + book.Author;
                });
                box.Text = await task;
            }
        }
    }
}
