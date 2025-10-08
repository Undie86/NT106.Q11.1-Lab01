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
    public partial class Bai08 : Form
    {
        private string chuoiMonAn = "";
        public Bai08()
        {
            InitializeComponent();
            TaiDanhSachMonAn();
        }
        private void TaiDanhSachMonAn()
        {
            lstMonAn.Items.Clear();
            if (chuoiMonAn != "")
            {
                string[] mangMonAn = chuoiMonAn.Split(';');
                foreach (string monAn in mangMonAn)
                {
                    if (monAn.Trim() != "")
                    {
                        lstMonAn.Items.Add(monAn.Trim());
                    }
                }
            }
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            string monAnMoi = txtNhapMonAn.Text.Trim();
            if (monAnMoi == "")
            {
                MessageBox.Show("Vui lòng nhập tên món ăn!", "Thông báo", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (chuoiMonAn == "")
            {
                chuoiMonAn = monAnMoi;
            }
            else
            {
                chuoiMonAn += ";" + monAnMoi;
            }
            TaiDanhSachMonAn();
            txtNhapMonAn.Clear();
            txtNhapMonAn.Focus();
            MessageBox.Show($"Đã thêm món '{monAnMoi}' vào danh sách!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnTimMonAn_Click(object sender, EventArgs e)
        {
            if (lstMonAn.Items.Count == 0)
            {
                MessageBox.Show("Danh sách món ăn trống! Vui lòng thêm món ăn.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKetQua.Clear();
                return;
            }
            Random ngauNhien = new Random();
            int chiSo = ngauNhien.Next(0, lstMonAn.Items.Count);
            string monAnNgauNhien = lstMonAn.Items[chiSo].ToString();
            txtKetQua.Text = monAnNgauNhien;
            lstMonAn.SelectedIndex = chiSo;
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có chắc muốn xóa toàn bộ danh sách món ăn?", 
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi == DialogResult.Yes)
            {
                chuoiMonAn = "";
                TaiDanhSachMonAn();
                txtKetQua.Clear();
                txtNhapMonAn.Clear();
                MessageBox.Show("Đã xóa toàn bộ danh sách món ăn!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
