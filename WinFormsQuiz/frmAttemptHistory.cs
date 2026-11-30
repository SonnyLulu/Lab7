using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace WinFormsQuiz
{
    public partial class frmAttemptHistory : Form
    {
        public frmAttemptHistory()
        {
            InitializeComponent();
            LoadAttempts();
        }

        
        private void LoadAttempts()
        {
            lvwAttempts.Items.Clear();

            if (!File.Exists("attempts.txt"))
            {
                MessageBox.Show("No quiz attempts have been saved yet.");
                return;
            }

            string[] lines = File.ReadAllLines("attempts.txt");

            foreach (string line in lines)
            {
                string[] parts = line.Split(',');

                if (parts.Length == 3)
                {
                    string username = parts[0];
                    string score = parts[1];
                    string date = parts[2];

                    lvwAttempts.Items.Add(
                        new ListViewItem(new[] { username, score, date }));
                }
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
