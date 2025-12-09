using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.LinkLabel;

namespace FileProject
{
    public partial class Index : Form
    {
        public Index()
        {
            InitializeComponent();
        }
        string file1Content = "";
        string file2Content = "";
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists("Index.txt"))
                {
                    using (FileStream fs = new FileStream("Index.txt", FileMode.Open, FileAccess.Read))
                    using (StreamReader reader = new StreamReader(fs))
                    {
                        file1Content = reader.ReadToEnd();
                    }

                    MessageBox.Show("Index.txt loaded!");
                }
                else
                {
                    MessageBox.Show("Index.txt not found! Run squeeze first.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox3.Text = file1Content;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            // search by ID and display room number in textBox1
            string key = textBox4.Text;

            using (FileStream inf = new FileStream("Index.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite))
            using (StreamReader sr = new StreamReader(inf))
            {
                string line = sr.ReadLine();
                while (line != null)
                {
                    string[] fields = line.Split('|');
                    if (fields[0] == key)
                    {
                        textBox1.Text = fields[1];
                        return;
                    }
                    else
                    { MessageBox.Show("ID not found"); }
                }
            }

                
        
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox4.Clear();

        }
    }
}
