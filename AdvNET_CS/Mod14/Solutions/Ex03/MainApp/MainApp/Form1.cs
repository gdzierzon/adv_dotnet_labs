using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Reflection;
using System.Collections;
using System.IO;
using AttributesLib;


namespace MainApp
{
    public partial class Form1 : Form
    {
        private Assembly asm = null!;   // loaded in Form1_Load
        private Dictionary<string, string> formData = new Dictionary<string, string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
                string path = Properties.Settings.Default.LibraryPath;  //it can't find this file

                asm = Assembly.LoadFrom(path);

                foreach (Type ty in asm.GetTypes())
                {
                    if (ty.IsSubclassOf(typeof(Form)))
                    {
                        object[] attr = ty.GetCustomAttributes(typeof(FormDescriptionAttribute), false);
                        string description = ((FormDescriptionAttribute)attr[0]).Description;

                        listBox1.Items.Add(description);
                        formData[description] = ty.FullName!;
                        // store fullname because we will need
                        // it to create the form later
                    }
                }
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex >= 0)
            {
                string descriptiveName = listBox1.SelectedItem!.ToString()!;
                string fullName = (string)formData[descriptiveName];
                Form theForm = (Form)asm.CreateInstance(fullName)!;
                theForm.ShowDialog();
            }
        }
    }
}