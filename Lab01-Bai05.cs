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
    public partial class Bai05 : Form
    {
        public Bai05()
        {
            InitializeComponent();
        }
        private void Bai05_Load(object sender, EventArgs e)
        {
            cboChucNang.SelectedIndex = 0;
        }
        private void btnTinhCacGiaTri_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtNhapA.Text == "" || txtNhapB.Text == "")
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ giá trị A và B!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                int soA = int.Parse(txtNhapA.Text);
                int soB = int.Parse(txtNhapB.Text);
                if (cboChucNang.SelectedIndex == -1)
                {
                    MessageBox.Show("Vui lòng chọn chức năng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                rtbKetQua.Clear();
                string ketQua = "";
                if (cboChucNang.SelectedIndex == 0) 
                {
                    ketQua += $"BẢNG CỬU CHƯƠNG TỪ {soB} ĐẾN {soA}\r\n";
                    ketQua += "==================================================\r\n";
                    if (soB > soA)
                    {
                        int temp = soA;
                        soA = soB;
                        soB = temp;
                    }
                    for (int i = soB; i <= soA; i++)
                    {
                        ketQua += $"\nBảng cửu chương {i}:\r\n";
                        for (int j = 1; j <= 10; j++)
                        {
                            ketQua += $"{i} x {j} = {i * j}\r\n";
                        }
                    }
                }
                else if (cboChucNang.SelectedIndex == 1) 
                {
                    ketQua += "TÍNH TOÁN GIÁ TRỊ\r\n";
                    ketQua += "==================================================\r\n";
                    int hieu = soA - soB;
                    ketQua += $"\n1. Tính ({soA} - {soB})! = {hieu}!\r\n";
                    if (hieu < 0)
                    {
                        ketQua += "   Kết quả: Không thể tính giai thừa của số âm!\r\n";
                    }
                    else if (hieu > 20)
                    {
                        ketQua += "   Kết quả: Số quá lớn, không thể tính toán!\r\n";
                    }
                    else
                    {
                        long giaiThua = 1;
                        for (int i = 2; i <= hieu; i++)
                        {
                            giaiThua *= i;
                        }
                        ketQua += $"   Kết quả: {giaiThua}\r\n";
                    }
                    ketQua += $"\n2. Tính S = {soA}^1 + {soA}^2 + ... + {soA}^{soB}\r\n";
                    
                    if (soB < 1)
                    {
                        ketQua += "   Kết quả: B phải lớn hơn hoặc bằng 1!\r\n";
                    }
                    else
                    {
                        double tongLuyThua = 0;
                        for (int i = 1; i <= soB; i++)
                        {
                            double luyThua = 1;
                            for(int j = 0; j < i; j++)
                            {
                                luyThua = luyThua * soA;
                            }
                            tongLuyThua += luyThua;
                        }
                        ketQua += $"   S = {tongLuyThua}\r\n";
                    }
                }
                rtbKetQua.Text = ketQua;
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtNhapA.Clear();
            txtNhapB.Clear();
            rtbKetQua.Clear();
            cboChucNang.SelectedIndex = 0;
            txtNhapA.Focus();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có muốn thoát không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
