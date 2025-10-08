using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Bai06 : Form
    {
        public Bai06()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txtDay.Text, out int ngay) || 
                    !int.TryParse(txtMonth.Text, out int thang))
                {
                    MessageBox.Show("Vui lòng nhập ngày và tháng hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (thang < 1 || thang > 12)
                {
                    MessageBox.Show("Tháng phải từ 1 đến 12!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (ngay < 1 || ngay > 31)
                {
                    MessageBox.Show("Ngày không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string cungHoangDao = TimCungHoangDao(ngay, thang);
                txtResult.Text = cungHoangDao;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string TimCungHoangDao(int ngay, int thang)
        {
            string cungHoangDao = "";

            switch (thang)
            {
                case 1:
                    cungHoangDao = (ngay <= 20) ? "Cung Ma Kết" : "Cung Bảo Bình";
                    break;
                case 2:
                    cungHoangDao = (ngay <= 19) ? "Cung Bảo Bình" : "Cung Song Ngư";
                    break;
                case 3:
                    cungHoangDao = (ngay <= 20) ? "Cung Song Ngư" : "Cung Bạch Dương";
                    break;
                case 4:
                    cungHoangDao = (ngay <= 20) ? "Cung Bạch Dương" : "Cung Kim Ngưu";
                    break;
                case 5:
                    cungHoangDao = (ngay <= 21) ? "Cung Kim Ngưu" : "Cung Song Tử";
                    break;
                case 6:
                    cungHoangDao = (ngay <= 21) ? "Cung Song Tử" : "Cung Cự Giải";
                    break;
                case 7:
                    cungHoangDao = (ngay <= 22) ? "Cung Cự Giải" : "Cung Sư Tử";
                    break;
                case 8:
                    cungHoangDao = (ngay <= 22) ? "Cung Sư Tử" : "Cung Xử Nữ";
                    break;
                case 9:
                    cungHoangDao = (ngay <= 23) ? "Cung Xử Nữ" : "Cung Thiên Bình";
                    break;
                case 10:
                    cungHoangDao = (ngay <= 23) ? "Cung Thiên Bình" : "Cung Thần Nông";
                    break;
                case 11:
                    cungHoangDao = (ngay <= 22) ? "Cung Thần Nông" : "Cung Nhân Mã";
                    break;
                case 12:
                    cungHoangDao = (ngay <= 21) ? "Cung Nhân Mã" : "Cung Ma Kết";
                    break;
                default:
                    cungHoangDao = "Không xác định";
                    break;
            }
            return cungHoangDao;
        }
    }
}
