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
    public partial class BAI7 : Form
    {
        public BAI7()
        {
            InitializeComponent();
        }

        private void Enter_Click(object sender, EventArgs e)
        {
            Info.Clear();
            string input = Input.Text.Trim();

            if (!input.Contains(","))
            {
                MessageBox.Show("Sai format! Dữ liệu phải chứa dấu phẩy (,)", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] parts = input.Split(',');
            if (parts.Length < 2)
            {
                MessageBox.Show("Sai format! Phải có ít nhất 1 điểm.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string hoTen = parts[0].Trim();
            double[] diem;

            try
            {
                diem = parts.Skip(1)
                            .Select(p => double.Parse(p.Trim()))
                            .ToArray();
            }
            catch
            {
                MessageBox.Show("Sai format điểm! Điểm phải là số.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (diem.Any(d => d < 0 || d > 10))
            {
                MessageBox.Show("Sai format! Điểm phải nằm trong khoảng 0 - 10.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Info.AppendText("Đã nhập đúng format!\r\n\r\n");
            Info.AppendText("Họ và tên: " + hoTen + "\r\n\r\n");

            for (int i = 0; i < diem.Length; i++)
            {
                Info.AppendText($"Môn {i + 1}: {diem[i]}");
                if (i < diem.Length - 1)
                    Info.AppendText("     "); 
            }
            Info.AppendText("\r\n\r\n");

            double dtb = diem.Average();
            Info.AppendText($"\r\nĐiểm trung bình: {dtb:F2}\r\n");

            double max = diem.Max();
            double min = diem.Min();
            Info.AppendText($"Môn cao nhất: {max}\r\n");
            Info.AppendText($"Môn thấp nhất: {min}\r\n");

            int dau = diem.Count(d => d >= 5);
            int rot = diem.Length - dau;
            Info.AppendText($"\r\nSố môn đậu: {dau}\r\n");
            Info.AppendText($"Số môn không đậu: {rot}\r\n");

            string xeploai;
            if (dtb >= 8 && diem.All(d => d >= 6.5))
                xeploai = "Giỏi";
            else if (dtb >= 6.5 && diem.All(d => d >= 5))
                xeploai = "Khá";
            else if (dtb >= 5 && diem.All(d => d >= 3.5))
                xeploai = "Trung bình";
            else if (dtb >= 3.5 && diem.All(d => d >= 2))
                xeploai = "Yếu";
            else
                xeploai = "Kém";

            Info.AppendText($"\r\nXếp loại: {xeploai}");
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();   
        }
    }
}
   
