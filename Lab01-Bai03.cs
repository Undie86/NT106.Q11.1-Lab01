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
    public partial class Bai03 : Form
    {
        public Bai03()
        {
            InitializeComponent();
        }
        private void btnDoc_Click(object sender, EventArgs e)
        {
            textBox2.Clear();
            try
            {
                int so = int.Parse(textBox1.Text.Trim());
                if (so < 0 || so > 9)
                {
                    MessageBox.Show("Vui lòng nhập số từ 0 đến 9!", "Lỗi nhập liệu",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string ketQua = "";
                switch (so)
                {
                    case 0:
                        ketQua = "Không";
                        break;
                    case 1:
                        ketQua = "Một";
                        break;
                    case 2:
                        ketQua = "Hai";
                        break;
                    case 3:
                        ketQua = "Ba";
                        break;
                    case 4:
                        ketQua = "Bốn";
                        break;
                    case 5:
                        ketQua = "Năm";
                        break;
                    case 6:
                        ketQua = "Sáu";
                        break;
                    case 7:
                        ketQua = "Bảy";
                        break;
                    case 8:
                        ketQua = "Tám";
                        break;
                    case 9:
                        ketQua = "Chín";
                        break;
                }

                textBox2.Text = ketQua;
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập một số nguyên!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox1.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
