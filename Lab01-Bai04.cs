using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace Lab01
{
    public partial class Bai04 : Form
    {
        // Sử dụng Dictionary để lưu trữ thông tin phim
        private Dictionary<string, ThongTinPhim> danhSachPhim = new Dictionary<string, ThongTinPhim>();
        
        // Dictionary lưu danh sách ghế đã bán theo phòng
        private Dictionary<int, HashSet<string>> danhSachGheDaBan = new Dictionary<int, HashSet<string>>();

        // Class để lưu thông tin phim
        private class ThongTinPhim
        {
            public string TenPhim { get; set; }
            public decimal GiaVe { get; set; }
            public int[] CacPhongChieu { get; set; }
        }

        public Bai04()
        {
            InitializeComponent();
            khoiTaoDuLieuPhim();
            taiDanhSachPhim();
        }

        private string layLoaiGhe(string maGhe)
        {
            if (maGhe == "A1" || maGhe == "A5" || maGhe == "C1" || maGhe == "C5")
                return "Vớt";
            if (maGhe == "B2" || maGhe == "B3" || maGhe == "B4")
                return "VIP";
            return "Thường";
        }

        private decimal layHeSoGia(string loaiGhe)
        {
            if (loaiGhe == "Vớt")
                return 0.25m;
            if (loaiGhe == "VIP")
                return 2.0m;
            return 1.0m;
        }

        private void khoiTaoDuLieuPhim()
        {
            // Sử dụng Dictionary để lưu trữ thông tin phim
            danhSachPhim.Add("Đào, phở và piano", new ThongTinPhim
            {
                TenPhim = "Đào, phở và piano",
                GiaVe = 45000m,
                CacPhongChieu = new int[] { 1, 2, 3 }
            });

            danhSachPhim.Add("Mai", new ThongTinPhim
            {
                TenPhim = "Mai",
                GiaVe = 100000m,
                CacPhongChieu = new int[] { 2, 3 }
            });

            danhSachPhim.Add("Gặp lại chị bầu", new ThongTinPhim
            {
                TenPhim = "Gặp lại chị bầu",
                GiaVe = 70000m,
                CacPhongChieu = new int[] { 1 }
            });

            danhSachPhim.Add("Tarot", new ThongTinPhim
            {
                TenPhim = "Tarot",
                GiaVe = 90000m,
                CacPhongChieu = new int[] { 3 }
            });

            // Khởi tạo Dictionary ghế đã bán cho từng phòng
            for (int i = 1; i <= 3; i++)
            {
                danhSachGheDaBan[i] = new HashSet<string>();
            }
        }

        private void taiDanhSachPhim()
        {
            cboMovie.Items.Clear();
            cboMovie.Items.Add("-- Chọn phim --");
            foreach (var phim in danhSachPhim.Keys)
            {
                cboMovie.Items.Add(phim);
            }
            cboMovie.SelectedIndex = 0;
        }

        private void cboMovie_SelectedIndexChanged(object sender, EventArgs e)
        {
            cboRoom.Items.Clear();
            cboRoom.Items.Add("-- Chọn phòng --");
            
            if (cboMovie.SelectedIndex > 0)
            {
                string tenPhim = cboMovie.SelectedItem.ToString();
                if (danhSachPhim.ContainsKey(tenPhim))
                {
                    ThongTinPhim phim = danhSachPhim[tenPhim];
                    foreach (int soPhong in phim.CacPhongChieu)
                    {
                        cboRoom.Items.Add("Phòng " + soPhong);
                    }
                }
            }
            
            cboRoom.SelectedIndex = 0;
            clbSeats.Items.Clear();
        }

        private void cboRoom_SelectedIndexChanged(object sender, EventArgs e)
        {
            clbSeats.Items.Clear();
            
            if (cboRoom.SelectedIndex > 0)
            {
                taoGiaoDienGhe();
            }
        }

        private void taoGiaoDienGhe()
        {
            int soPhong = int.Parse(cboRoom.SelectedItem.ToString().Replace("Phòng ", ""));
            string[] cacDayGhe = { "A", "B", "C" };

            // Vì CheckedListBox với MultiColumn fill theo cột dọc trước,
            // ta phải thêm items theo thứ tự cột để hiển thị đúng hàng ngang
            // Thứ tự thêm: A1, B1, C1, A2, B2, C2, A3, B3, C3, A4, B4, C4, A5, B5, C5
            for (int j = 1; j <= 5; j++) // Lặp theo cột (1, 2, 3, 4, 5)
            {
                for (int i = 0; i < cacDayGhe.Length; i++) // Lặp theo hàng (A, B, C)
                {
                    string maGhe = cacDayGhe[i] + j;
                    string loaiGhe = layLoaiGhe(maGhe);
                    
                    string icon = loaiGhe == "VIP" ? "🟦" : loaiGhe == "Vớt" ? "⬜" : "⬜";
                    string textHienThi = $"{icon} {maGhe} ({loaiGhe})";

                    // Kiểm tra ghế đã bán bằng Dictionary
                    if (danhSachGheDaBan.ContainsKey(soPhong) && danhSachGheDaBan[soPhong].Contains(maGhe))
                    {
                        textHienThi = $"⬛ {maGhe} (Đã bán)";
                    }

                    clbSeats.Items.Add(textHienThi);
                }
            }

            // Vô hiệu hóa các ghế đã bán
            for (int i = 0; i < clbSeats.Items.Count; i++)
            {
                string item = clbSeats.Items[i].ToString();
                if (item.Contains("Đã bán"))
                {
                    clbSeats.SetItemCheckState(i, CheckState.Indeterminate);
                }
            }
        }

        private void clbSeats_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (clbSeats.Items[e.Index].ToString().Contains("Đã bán"))
            {
                e.NewValue = e.CurrentValue;
                return;
            }

            if (e.NewValue == CheckState.Checked)
            {
                int soPhongHienTai = int.Parse(cboRoom.SelectedItem.ToString().Replace("Phòng ", ""));
                
                // Sử dụng HashSet để lưu các phòng đã chọn
                HashSet<int> cacPhongDaChon = new HashSet<int>();
                
                for (int i = 0; i < clbSeats.Items.Count; i++)
                {
                    if (i != e.Index && clbSeats.GetItemChecked(i))
                    {
                        cacPhongDaChon.Add(soPhongHienTai);
                    }
                }

                if (cacPhongDaChon.Count >= 2 && !cacPhongDaChon.Contains(soPhongHienTai))
                {
                    MessageBox.Show("Không thể chọn vé ở nhiều hơn 2 phòng chiếu!", "Cảnh báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    e.NewValue = e.CurrentValue;
                }
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (txtCustomerName.Text.Trim() == "")
            {
                MessageBox.Show("Vui lòng nhập họ và tên khách hàng!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (clbSeats.CheckedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboRoom.SelectedIndex <= 0)
            {
                MessageBox.Show("Vui lòng chọn phòng chiếu!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int soPhong = int.Parse(cboRoom.SelectedItem.ToString().Replace("Phòng ", ""));
            string tenPhim = cboMovie.SelectedItem.ToString();
            
            // Lấy thông tin phim từ Dictionary
            ThongTinPhim phim = danhSachPhim[tenPhim];

            string hoaDon = "";
            hoaDon += "╔════════════════════════════════════════════════════╗\r\n";
            hoaDon += "║        THÔNG TIN ĐẶT VÉ XEM PHIM                   ║\r\n";
            hoaDon += "╠════════════════════════════════════════════════════╣\r\n";
            hoaDon += $"  Họ và tên: {txtCustomerName.Text}\r\n";
            hoaDon += "╠════════════════════════════════════════════════════╣\r\n";
            
            decimal tongTien = 0;

            hoaDon += "  CHI TIẾT VÉ:\r\n";
            hoaDon += "  ──────────────────────────────────────────────────\r\n";
            hoaDon += $"\n  🎬 Phim: {phim.TenPhim}\r\n";
            hoaDon += $"  📍 Phòng chiếu {soPhong}:\r\n";

            // Tạo List để lưu các ghế đã chọn và sắp xếp
            List<string> gheChecked = new List<string>();
            foreach (var item in clbSeats.CheckedItems)
            {
                gheChecked.Add(item.ToString());
            }
            gheChecked.Sort();

            foreach (string item in gheChecked)
            {
                // Trích xuất mã ghế từ text
                // Format: "🟦 A1 (VIP)" hoặc "⬜ B2 (Thường)"
                string[] parts = item.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string maGhe = parts[1]; // Lấy phần tử thứ 2 là mã ghế
                
                string loaiGhe = layLoaiGhe(maGhe);
                decimal heSo = layHeSoGia(loaiGhe);
                decimal giaTienVe = phim.GiaVe * heSo;
                tongTien += giaTienVe;
                
                string icon = loaiGhe == "VIP" ? "🎫" : loaiGhe == "Vớt" ? "🎟️" : "🎬";
                hoaDon += $"     {icon} Ghế {maGhe} ({loaiGhe}): {giaTienVe:N0}đ\r\n";
                
                // Thêm vé vào Dictionary ghế đã bán
                if (!danhSachGheDaBan[soPhong].Contains(maGhe))
                {
                    danhSachGheDaBan[soPhong].Add(maGhe);
                }
            }
            
            hoaDon += "\n╠════════════════════════════════════════════════════╣\r\n";
            hoaDon += $"  💰 TỔNG TIỀN: {tongTien:N0}đ\r\n";
            hoaDon += "╚════════════════════════════════════════════════════╝\r\n";
            
            txtResult.Text = hoaDon;
            taoGiaoDienGhe();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtCustomerName.Clear();
            cboMovie.SelectedIndex = 0;
            cboRoom.SelectedIndex = 0;
            clbSeats.Items.Clear();
            txtResult.Clear();
        }
    }
}
