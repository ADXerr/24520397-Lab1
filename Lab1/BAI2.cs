using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Lab1
{
    public partial class BAI2 : Form
    {
        public BAI2()
        {
            InitializeComponent();
        }

        private void Find_Click(object sender, EventArgs e)
        {
            double num1, num2, num3;
            string message = "Vui lòng nhập số hợp lệ!";

            if (!double.TryParse(SoThuNhat.Text, out num1) ||
                !double.TryParse(SoThuHai.Text, out num2) ||
                !double.TryParse(SoThuBa.Text, out num3))
            {
                MessageBox.Show(message);
            }
            else
            {
                double max = Math.Max(num1, Math.Max(num2, num3));
                double min = Math.Min(num1, Math.Min(num2, num3));

                Max.Text = max.ToString();
                Min.Text = min.ToString();

            }

        }

        private void Delete_Click(object sender, EventArgs e)
        {
            SoThuNhat.Clear();
            SoThuHai.Clear();
            SoThuBa.Clear();
            Max.Clear();
            Min.Clear();

            SoThuNhat.Focus();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}