using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab1
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void Bai1_Click(object sender, EventArgs e)
        {
            BAI1 f = new BAI1();  
            this.Hide();           
            f.ShowDialog();        
            this.Show();
        }

        private void Bai2_Click(object sender, EventArgs e)
        {
            BAI2 f = new BAI2();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai3_Click(object sender, EventArgs e)
        {
            BAI3 f = new BAI3();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai4_Click(object sender, EventArgs e)
        {
            BAI4 f = new BAI4();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai5_Click(object sender, EventArgs e)
        {
            BAI5 f = new BAI5();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai6_Click(object sender, EventArgs e)
        {
            BAI6 f = new BAI6();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai7_Click(object sender, EventArgs e)
        {
            BAI7 f = new BAI7();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Bai8_Click(object sender, EventArgs e)
        {
            BAI8 f = new BAI8();
            this.Hide();
            f.ShowDialog();
            this.Show();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
