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
    public partial class BAI8 : Form
    {
        public BAI8()
        {
            InitializeComponent();
            ListMonAn.Text = string.Join(Environment.NewLine, danhSachMonAn.Split(new[] { DELIMITER }, 
                StringSplitOptions.RemoveEmptyEntries));
        }

        private const string DELIMITER = ",";

        private string danhSachMonAn = "Bún riêu,Bún thịt nướng,Cơm tấm sườn trứng,Phở,Gỏi cuốn";

        private Random random = new Random();
        private void Add_Click(object sender, EventArgs e)
        {
            string monAnMoi = MonAn.Text.Trim();

            if (!string.IsNullOrEmpty(monAnMoi))
            {
                danhSachMonAn += DELIMITER + monAnMoi;

                string[] monAnArray = danhSachMonAn.Split(new[] { DELIMITER }, StringSplitOptions.RemoveEmptyEntries);
                ListMonAn.Text = string.Join(Environment.NewLine, monAnArray);

                MonAn.Clear();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!");
            }
        }

        private void Find_Click(object sender, EventArgs e)
        {
            string[] monAnArray = danhSachMonAn.Split(new[] { DELIMITER }, StringSplitOptions.RemoveEmptyEntries);

            if (monAnArray.Length == 0)
            {
                MonAnHomNay.Text = "Danh sách rỗng";
                return;
            }

            int soLuongMonAn = monAnArray.Length;

            int chiSoNgauNhien = random.Next(soLuongMonAn);

            string monAnChon = monAnArray[chiSoNgauNhien];
            MonAnHomNay.Text = monAnChon;
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            danhSachMonAn = "";
            ListMonAn.Clear();
            MonAnHomNay.Clear();
        }
        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
