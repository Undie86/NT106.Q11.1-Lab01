using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace Lab01
{
    public partial class Bai07 : Form
    {
        public Bai07()
        {
            InitializeComponent();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            try
            {
                string chuoiNhap = txtInput.Text.Trim();
                
                if (chuoiNhap == "")
                {
                    MessageBox.Show("Vui lòng nhập thông tin sinh viên!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string[] cacPhan = chuoiNhap.Split(',');
                if (cacPhan.Length < 2)
                {
                    txtOutput.Text = "Đã nhập SAI format!\r\n" +
                        "Format đúng: Họ tên, điểm1, điểm2, ..., điểmN";
                    return;
                }
                string tenSinhVien = cacPhan[0].Trim();
                if (tenSinhVien == "")
                {
                    txtOutput.Text = "Đã nhập SAI format!\r\n" +
                        "Tên sinh viên không được để trống.";
                    return;
                }
                List<double> danhSachDiem = new List<double>();
                for (int i = 1; i < cacPhan.Length; i++)
                {
                    string phanDiem = cacPhan[i].Trim();
                    if (phanDiem == "")
                        continue;
                    double diem;
                    if (!double.TryParse(phanDiem, NumberStyles.Float, CultureInfo.InvariantCulture, out diem))
                    {
                        txtOutput.Text = "Đã nhập SAI format!\r\n" +
                            $"Điểm '{phanDiem}' không hợp lệ. Điểm phải là số.";
                        return;
                    }
                    if (diem < 0 || diem > 10)
                    {
                        txtOutput.Text = "Đã nhập SAI format!\r\n" +
                            $"Điểm '{diem}' không hợp lệ. Điểm phải trong khoảng 0-10.";
                        return;
                    }
                    
                    danhSachDiem.Add(diem);
                }
                if (danhSachDiem.Count == 0)
                {
                    txtOutput.Text = "Đã nhập SAI format!\r\n" +
                        "Phải có ít nhất một điểm hợp lệ.";
                    return;
                }
                xuLyThongTinSinhVien(tenSinhVien, danhSachDiem);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void xuLyThongTinSinhVien(string tenSinhVien, List<double> danhSachDiem)
        {
            string ketQua = "";
            ketQua += "Đã nhập ĐÚNG format!\r\n\r\n";
            ketQua += $"Họ và tên: {tenSinhVien}\r\n\r\n";
            ketQua += "Danh sách điểm:\r\n";
            for (int i = 0; i < danhSachDiem.Count; i++)
            {
                ketQua += $"Môn {i + 1}: {danhSachDiem[i]:0.0}";
                if (i < danhSachDiem.Count - 1)
                    ketQua += "    ";
                if ((i + 1) % 4 == 0 && i < danhSachDiem.Count - 1)
                    ketQua += "\r\n";
            }
            ketQua += "\r\n\r\n";
            double diemTrungBinh = 0;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                diemTrungBinh += danhSachDiem[i];
            }
            diemTrungBinh = diemTrungBinh / danhSachDiem.Count;
            ketQua += $"Điểm trung bình: {diemTrungBinh:0.00}\r\n\r\n";
            double diemCaoNhat = danhSachDiem[0];
            double diemThapNhat = danhSachDiem[0];
            int viTriDiemCaoNhat = 0;
            int viTriDiemThapNhat = 0;
            for(int i=1; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] > diemCaoNhat)
                {
                    diemCaoNhat = danhSachDiem[i];
                    viTriDiemCaoNhat = i;
                }
                if(danhSachDiem[i] < diemThapNhat)
                {
                    diemThapNhat = danhSachDiem[i];
                    viTriDiemThapNhat = i;
                }
            }
            ketQua += $"Môn có điểm cao nhất: Môn {viTriDiemCaoNhat + 1} ({diemCaoNhat:0.0})\r\n";
            ketQua += $"Môn có điểm thấp nhất: Môn {viTriDiemThapNhat + 1} ({diemThapNhat:0.0})\r\n\r\n";
            int soMonDau = 0;
            int soMonRot = 0;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] >= 5)
                {
                    soMonDau++;
                }
                else
                {
                    soMonRot++;
                }
            }
            ketQua += $"Số môn đậu: {soMonDau}\r\n";
            ketQua += $"Số môn không đậu: {soMonRot}\r\n\r\n";
            string xepLoai = xepLoaiSinhVien(diemTrungBinh, danhSachDiem);
            ketQua += $"Xếp loại: {xepLoai}";
            
            txtOutput.Text = ketQua;
        }

        private string xepLoaiSinhVien(double diemTrungBinh, List<double> danhSachDiem)
        {
            bool dieuKienGioi = true;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] < 6.5)
                {
                    dieuKienGioi = false;
                    break;
                }
            }
            if (diemTrungBinh >= 8 && dieuKienGioi)
                return "Giỏi";
            bool dieuKienKha = true;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] < 5)
                {
                    dieuKienKha = false;
                    break;
                }
            }
            if (diemTrungBinh >= 6.5 && dieuKienKha)
                return "Khá";
            bool dieuKienTB = true;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] < 3.5)
                {
                    dieuKienTB = false;
                    break;
                }
            }
            if (diemTrungBinh >= 5 && dieuKienTB)
                return "Trung bình";
            bool dieuKienYeu = true;
            for(int i=0; i<danhSachDiem.Count; i++)
            {
                if(danhSachDiem[i] < 2)
                {
                    dieuKienYeu = false;
                    break;
                }
            }
            if (diemTrungBinh >= 3.5 && dieuKienYeu)
                return "Yếu";
            return "Kém";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtInput.Clear();
            txtOutput.Clear();
            txtInput.Focus();
        }
    }
}
