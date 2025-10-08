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
    public partial class BAI4 : Form
    {
        public BAI4()
        {
            InitializeComponent();
            Data();
        }
        Dictionary<string, (int giaVe, List<int> phong)> dsPhim = new Dictionary<string, (int, List<int>)>();
        HashSet<string> gheDaDat = new HashSet<string>();
        void Data()
        {
            dsPhim["Đào, phở và piano"] = (45000, new List<int> { 1, 2, 3 });
            dsPhim["Mai"] = (100000, new List<int> { 2, 3 });
            dsPhim["Gặp lại chị bầu"] = (70000, new List<int> { 1 });
            dsPhim["Tarot"] = (90000, new List<int> { 3 });

            FilmName.Items.AddRange(new object[] { "Đào, phở và piano", "Mai", "Gặp lại chị bầu", "Tarot" });
            Room.Items.AddRange(new object[] { "1", "2", "3" });

            Seat.Items.AddRange(new object[]
            {
                "A1","A2","A3","A4","A5",
                "B1","B2","B3","B4","B5",
                "C1","C2","C3","C4","C5"
            });
        }

        private void Submit_Click(object sender, EventArgs e)
        {
            string ten = CustomName.Text.Trim();
            string phim = FilmName.Text;
            string phong = Room.Text;
            string ghe = Seat.Text;

            if (string.IsNullOrEmpty(ten) || string.IsNullOrEmpty(phim) ||
                string.IsNullOrEmpty(phong) || string.IsNullOrEmpty(ghe))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (gheDaDat.Contains(phim + phong + ghe))
            {
                MessageBox.Show("Ghế này đã được đặt cho phim này!");
                return;
            }

            var info = dsPhim[phim];
            int phongSo = int.Parse(phong);
            if (!info.phong.Contains(phongSo))
            {
                MessageBox.Show("Phim này không chiếu ở phòng đã chọn!");
                return;
            }

            double gia = info.giaVe;

            if (new[] { "A1", "A5", "C1", "C5" }.Contains(ghe))
                gia *= 0.25;
            else if (new[] { "B2", "B3", "B4" }.Contains(ghe))
                gia *= 2;

            gheDaDat.Add(phim + phong + ghe);

            InfoCustomer.Text = ten;
            InfoFilm.Text = phim;
            InfoRoom.Text = phong;
            InfoSeat.Text = ghe;
            Cost.Text = gia.ToString("N0") + " đ";
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
