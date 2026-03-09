using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai3Chuong4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn thoát?", 
                                                  "Thoát chương trình", 
                                                  MessageBoxButtons.YesNo, 
                                                  MessageBoxIcon.Question);
            if(result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
        private void checkBox_CheckedChanged(object sender, EventArgs e)
        {
            radioButton1.Visible = checkBox1.Checked;
            radioButton2.Visible = checkBox1.Checked;
        }

        private void btnThucHien_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("Vui lòng nhập đơn giá và số lượng", "Yêu cầu");
            }
            int donGia = int.Parse(textBox2.Text);
            int soLuong = int.Parse(textBox3.Text);

            double tongtien = soLuong * donGia;

            if(radioButton1.Checked)
            {
                tongtien = tongtien * 0.95;
            }
            if(radioButton2.Checked)
            {
                tongtien = tongtien * 0.9;
            }
            if(!checkBox1.Checked)
            {
                tongtien = tongtien;
            }
            textBox4.Text = tongtien.ToString();

        }
    }
}
