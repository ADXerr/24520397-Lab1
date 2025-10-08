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
    public partial class BAI3 : Form
    {
        public BAI3()
        {
            InitializeComponent();
        }
        string[] chuSo = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };
        string[] hang = { "", "nghìn", "triệu", "tỷ" };
        
        private string Doc3So(int n)
        {
            int tram = n / 100;
            int chuc = (n % 100) / 10;
            int donvi = n % 10;
            string kq = "";

            if (tram > 0)
            {
                kq += chuSo[tram] + " trăm";
                if (chuc == 0 && donvi > 0)
                    kq += " linh";
            }

            if (chuc > 0)
            {
                if (chuc == 1)
                    kq += " mười";
                else
                    kq += " " + chuSo[chuc] + " mươi";
            }

            if (donvi > 0)
            {
                if (chuc > 1 && donvi == 1)
                    kq += " mốt";
                else if (donvi == 5 && chuc != 0)
                    kq += " lăm";
                else
                    kq += " " + chuSo[donvi];
            }

            return kq.Trim();
        }

        private string DocSo(long n)
        {
            if (n == 0) return "Không";

            string kq = "";
            int i = 0;
            while (n > 0)
            {
                int block = (int)(n % 1000);
                if (block != 0)
                {
                    string blockStr = Doc3So(block);
                    kq = blockStr + " " + hang[i] + " " + kq;
                }
                n /= 1000;
                i++;
            }

            return kq.Trim();
        }

        private void Read_Click(object sender, EventArgs e)
        {
            long num;
            string message = "Vui lòng nhập số nguyên!";
            if(!long.TryParse(Num.Text.Trim(), out num))
            {
                MessageBox.Show(message);
            }
            else
            {
                KetQua.Text = DocSo(num);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            Num.Clear();
            KetQua.Clear();
            Num.Focus();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
