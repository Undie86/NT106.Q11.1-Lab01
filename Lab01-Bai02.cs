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
    public partial class Bai02 : Form
    {
        public Bai02()
        {
            InitializeComponent();
        }
        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                double so1 = double.Parse(txtSoThuNhat.Text, CultureInfo.InvariantCulture);
                double so2 = double.Parse(txtSoThuHai.Text, CultureInfo.InvariantCulture);
                double so3 = double.Parse(txtSoThuBa.Text, CultureInfo.InvariantCulture);
                double soLonNhat;
                if (so1 >= so2 && so1 >= so3) {
                    soLonNhat = so1;
                } else if (so2 >= so1 && so2 >= so3) {
                    soLonNhat = so2;
                } else {
                    soLonNhat = so3;
                }
                double soNhoNhat;
                if (so1 <= so2 && so1 <= so3) {
                    soNhoNhat = so1;
                } else if (so2 <= so1 && so2 <= so3) {
                    soNhoNhat = so2;
                } else {
                    soNhoNhat = so3;
                }
                txtSoLonNhat.Text = soLonNhat.ToString(CultureInfo.InvariantCulture);
                txtSoNhoNhat.Text = soNhoNhat.ToString(CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ!");
            }
        }
        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtSoThuNhat.Clear();
            txtSoThuHai.Clear();
            txtSoThuBa.Clear();
            txtSoLonNhat.Clear();
            txtSoNhoNhat.Clear();
            txtSoThuNhat.Focus();
        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
