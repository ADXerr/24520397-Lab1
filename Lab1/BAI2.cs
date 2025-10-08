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
            int num1, num2, num3;
            string message = "Vui lòng nhập số nguyên!";
          
            bool isNum1 = int.TryParse(SoThuNhat.Text.Trim(), out num1);
            bool isNum2 = int.TryParse(SoThuHai.Text.Trim(), out num2);
            bool isNum3 = int.TryParse(SoThuBa.Text.Trim(), out num3);

            if (!isNum1 || !isNum2 || !isNum3)
            {
                MessageBox.Show(message);
            }
            else
            {
                int max = num1;
                if (num2 > max) max = num2;
                else if (num3 > max) max = num3;
                
                int min = num1;
                if (num2 < min) min = num2;
                else if (num3 < min) min = num3;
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