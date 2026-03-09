using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai4Chuong4
{
    public partial class formMain : Form
    {
        List<SinhVienChuyenNganh> dssv = new List<SinhVienChuyenNganh>();
        public formMain()
        {
            InitializeComponent();
        }
        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                {
                    e.Handled = true;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text) && string.IsNullOrEmpty(textBox2.Text) && string.IsNullOrEmpty(textBox3.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã sinh viên, họ tên và ngày sinh");
                return;
            }
            string ma = textBox2.Text;
            string ten = textBox1.Text;
            string nganh = comboBox1.Text;
            double diemtb = double.Parse(textBox3.Text);
            DateTime sinhnhat = DateTime.Parse(dateTimePicker1.Text);

            SinhVienChuyenNganh sv = new SinhVienChuyenNganh(ma, ten, sinhnhat, nganh, diemtb);

            dssv.Add(sv);

            label1.Text = "Kết quả: " + sv.getInfo();
        }
    }
}
