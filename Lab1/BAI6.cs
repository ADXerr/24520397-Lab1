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
    public partial class BAI6 : Form
    {
        public BAI6()
        {
            InitializeComponent();
        }

        private void Find_Click(object sender, EventArgs e)
        {
            string input = BirthDate.Text.Trim();
            DateTime date;

            if (!DateTime.TryParse(input, out date))
            {
                MessageBox.Show("Vui lòng nhập đúng ngày và định dạng ngày dd/mm/yyyy hoặc dd-mm-yyyy");
                BirthDate.Focus();
                return;
            }

            int day = date.Day;
            int month = date.Month;
            string cung = "";

            switch (month)
            {
                case 1:
                    cung = (day >= 21) ? "Bảo Bình" : "Ma Kết";
                    break;
                case 2:
                    cung = (day >= 20) ? "Song Ngư" : "Bảo Bình";
                    break;
                case 3:
                    cung = (day >= 21) ? "Bạch Dương" : "Song Ngư";
                    break;
                case 4:
                    cung = (day >= 21) ? "Kim Ngưu" : "Bạch Dương";
                    break;
                case 5:
                    cung = (day >= 22) ? "Song Tử" : "Kim Ngưu";
                    break;
                case 6:
                    cung = (day >= 22) ? "Cự Giải" : "Song Tử";
                    break;
                case 7:
                    cung = (day >= 23) ? "Sư Tử" : "Cự Giải";
                    break;
                case 8:
                    cung = (day >= 23) ? "Xử Nữ" : "Sư Tử";
                    break;
                case 9:
                    cung = (day >= 24) ? "Thiên Bình" : "Xử Nữ";
                    break;
                case 10:
                    cung = (day >= 24) ? "Thần Nông" : "Thiên Bình";
                    break;
                case 11:
                    cung = (day >= 23) ? "Nhân Mã" : "Thần Nông";
                    break;
                case 12:
                    cung = (day >= 22) ? "Ma Kết" : "Nhân Mã";
                    break;
            }

            KetQua.Text = cung;
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
