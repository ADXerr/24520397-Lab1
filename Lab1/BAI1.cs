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
    public partial class BAI1 : Form
    {
        public BAI1()
        {
            InitializeComponent();
        }

        private void SumButton_Click(object sender, EventArgs e)
        {
            int num1, num2;
            string message = "Vui lòng nhập số nguyên!";
            long sum = 0;
            if (!int.TryParse(SoThuNhat.Text.Trim(), out num1) || !int.TryParse(SoThuHai.Text.Trim(), out num2))
            {
                MessageBox.Show(message);
            }
            else
            {
                sum = num1 + num2;
                KetQua.Text = sum.ToString();
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
