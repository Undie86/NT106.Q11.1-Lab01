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
    public partial class Bai3_1 : Form
    {
        public Bai3_1()
        {
            InitializeComponent();
        }
        private void btnConvert_Click(object sender, EventArgs e)
        {
            var input = txtNumber.Text.Trim();
            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Vui lòng nhập số.");
                return;
            }
            if (!input.All(char.IsDigit))
            {
                MessageBox.Show("Chỉ được nhập chữ số 0-9.");
                return;
            }
            if (input.Length > 12)
            {
                MessageBox.Show("Chỉ hỗ trợ tối đa 12 chữ số.");
                return;
            }
            input = input.PadLeft(12, '0');
            string result = ReadNumber12Digits(input);
            lblResult.Text = result;
        }
        private static string ReadNumber12Digits(string digits)
        {
            string[] groups = new string[4]; // Tỷ, Triệu, Ngàn, Đơn vị (nghìn)
            for (int i = 0; i < 4; i++)
            {
                groups[i] = digits.Substring(i * 3, 3);
            }
            var names = new[] { "tỷ", "triệu", "ngàn", string.Empty };
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < groups.Length; i++)
            {
                string g = groups[i];
                bool isZeroGroup = g == "000";
                if (isZeroGroup)
                {
                    continue;
                }
                string part = ReadGroupOfThree(g, i != 0);
                if (part.Length > 0)
                {
                    if (sb.Length > 0) sb.Append(", ");
                    sb.Append(part);
                    if (!string.IsNullOrEmpty(names[i])) sb.Append(" ").Append(names[i]);
                }
            }
            if (sb.Length == 0) return "Không";
            sb[0] = char.ToUpper(sb[0]);
            return sb.ToString();
        }
        private static string ReadGroupOfThree(string group, bool forceReadHundreds)
        {
            int a = group[0] - '0';
            int b = group[1] - '0';
            int c = group[2] - '0';
            var words = new List<string>();
            if (a > 0)
            {
                words.Add(NumberToWord(a) + " trăm");
            }
            else if (forceReadHundreds && (b > 0 || c > 0))
            {
                words.Add("không trăm");
            }
            if (b > 1)
            {
                words.Add(NumberToWord(b) + " mươi");
            }
            else if (b == 1)
            {
                words.Add("mười");
            }
            else if (b == 0 && c > 0 && a > 0)
            {
                words.Add("lẻ");
            }
            if (c > 0)
            {
                if (b == 0 || b == 1)
                {
                    if (c == 5 && (b == 1 || b == 0 && a > 0))
                        words.Add("lăm");
                    else
                        words.Add(NumberToWord(c));
                }
                else
                {
                    if (c == 1)
                        words.Add("mốt");
                    else if (c == 5)
                        words.Add("lăm");
                    else
                        words.Add(NumberToWord(c));
                }
            }
            return string.Join(" ", words);
        }
        private static string NumberToWord(int n)
        {
            switch (n)
            {
                case 0: return "không";
                case 1: return "một";
                case 2: return "hai";
                case 3: return "ba";
                case 4: return "bốn";
                case 5: return "năm";
                case 6: return "sáu";
                case 7: return "bảy";
                case 8: return "tám";
                case 9: return "chín";
            }
            return string.Empty;
        }
        private void lblPrompt_Click(object sender, EventArgs e)
        {

        }
    }
}
