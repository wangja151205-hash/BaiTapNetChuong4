using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btap1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }

        private void toolTip1_Popup(object sender, PopupEventArgs e)
        {
            toolTip1.SetToolTip(textBoxA, "Nhập số nguyên");
            toolTip1.SetToolTip(textBoxB, "Nhập số nguyên");
            textBoxA.Focus();
        }

        private void btnTong_Click(object sender, EventArgs e) {
            if (textBoxA.Text == " " || textBoxB.Text == " ") {
                MessageBox.Show("Vui lòng nhập đủ thông tin");
                return;
            }
            int a, b;
            if (!int.TryParse(textBoxA.Text, out a) || !int.TryParse(textBoxB.Text, out b)) {
                MessageBox.Show("Vui lòng nhập số nguyên hợp lệ");
                return;
            }
            int tong = 0;
            if (a < b) {
                for (int i = a; i <= b; i++) {
                    tong += i;
                }
            } else {
                for (int i = b; i <= a; i++) {
                    tong += i;
                }
            }
            labelKQ.Text = "Tổng: " + tong;
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            textBoxA.Clear();
            textBoxB.Clear();
            labelKQ.Text = "Kết quả";
            textBoxA.Focus();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}