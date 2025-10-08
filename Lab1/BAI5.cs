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
    public partial class BAI5 : Form
    {
        public BAI5()
        {
            InitializeComponent();
        }

        private void Tinh_Click(object sender, EventArgs e)
        {
            int A, B;
            if (!int.TryParse(NumA.Text, out A) || !int.TryParse(NumB.Text, out B))
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!");
                return;
            }

            KetQua.Clear();
            string chon = ChucNang.Text;

            if (chon == "Bảng cửu chương")
            {
                int n = B - A;
                KetQua.AppendText($"Bảng cửu chương của {n}:\r\n");
                for (int i = 1; i <= 10; i++)
                {
                    KetQua.AppendText($"{n} x {i} = {n * i}\r\n");
                }
            }
            else if (chon == "Tính toán giá trị")
            {
                int hieu = A - B;

                long giaiThua = 1;
                for (int i = 1; i <= Math.Abs(hieu); i++)
                    giaiThua *= i;

                double S = 0;
                for (int i = 1; i <= B; i++)
                    S += Math.Pow(A, i);

                KetQua.AppendText($"(A - B)! = {giaiThua}\r\n");
                KetQua.AppendText($"Tổng S = {S}\r\n");
            }
            else
            {
                MessageBox.Show("Vui lòng chọn chức năng!");
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            NumA.Clear();
            NumB.Clear();
            KetQua.Clear();
            ChucNang.SelectedIndex = -1;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

