using System;
using System.Windows.Forms;

namespace Lab01
{
    public partial class Bai01 : Form
    {
        public Bai01()
        {
            InitializeComponent();
            textBox3.ReadOnly = true;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                int soThuNhat = int.Parse(textBox1.Text.Trim());
                int soThuHai = int.Parse(textBox2.Text.Trim());
                int tong = soThuNhat + soThuHai;
                textBox3.Text = tong.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Vui lòng nhập đúng 2 số nguyên!", "Lỗi nhập liệu",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Đã có lỗi xảy ra!", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}