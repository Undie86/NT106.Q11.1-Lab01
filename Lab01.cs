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
    public partial class Lab01 : Form
    {
        public Lab01()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var bai01Form = new Bai01();
            bai01Form.ShowDialog();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var bai02Form = new Bai02();
            bai02Form.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var bai03Form = new Bai03();
            bai03Form.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            var bai03_1Form = new Bai3_1();
            bai03_1Form.ShowDialog();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            var bai04Form = new Bai04();
            bai04Form.ShowDialog();
        }
        private void button6_Click(object sender, EventArgs e)
        {
            var bai05Form = new Bai05();
            bai05Form.ShowDialog();
        }
        private void button7_Click(object sender, EventArgs e)
        {
            var bai06Form = new Bai06();
            bai06Form.ShowDialog();
        }
        private void button8_Click(object sender, EventArgs e)
        {
            var bai07Form = new Bai07();
            bai07Form.ShowDialog();
        }
        private void button9_Click(object sender, EventArgs e)
        {
            var bai08Form = new Bai08();
            bai08Form.ShowDialog();
        }
    }
}
