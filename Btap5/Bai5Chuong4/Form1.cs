using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai5Chuong4
{
    public partial class Form1 : Form
    {
        int soThuNhat = 0;//Lưu kết quả (trong trường hợp đã tính) hoặc số đầu tiên nhập vào (trong trường hợp chưa tính)
        string operation = "";//Lưu các toán tử (+, -, *, /)
        bool isOperationPerformed = false;// Kiểm tra xem người dùng đã nhấn toán tử chưa
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }
        private void btn1_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn1.Text;
        }
        private void btn2_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn2.Text;
        }
        private void btn3_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn3.Text;
        }
        private void btn4_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn4.Text;
        }
        private void btn5_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn5.Text;
        }
        private void btn6_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn6.Text;
        }
        private void btn7_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn7.Text;
        }
        private void btn8_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn8.Text;
        }
        private void btn9_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn9.Text;
        }
        private void btn0_Click(object sender, EventArgs e)
        {
            textBox1.Text += btn0.Text;
        }
        private void btnCong_Click(object sender, EventArgs e)
        {
            soThuNhat = int.Parse(textBox1.Text);
            operation = "+";
            isOperationPerformed = true;
            textBox1.Clear();
        }
        private void BtnEqual_Click(object sender, EventArgs e)
        {
            int soThuHai = int.Parse(textBox1.Text);
            int ketQua = 0;
            if(isOperationPerformed == true)
            {
                if (operation == "+")
                {
                    ketQua = soThuNhat + soThuHai;
                }
                if (operation == "-")
                {
                    ketQua = soThuNhat - soThuHai;
                }
                if (operation == "*")
                {
                    ketQua = soThuNhat * soThuHai;
                }
                if (operation == "/")
                {
                    if(soThuHai == 0)
                    {
                        MessageBox.Show("Số bị chia phải khác 0!");
                    }
                    else
                    {
                        ketQua = soThuNhat / soThuHai;
                    }
                }
                textBox1.Text = ketQua.ToString();
            }
            else
            {
                MessageBox.Show("Vui lòng nhập toán tử để thực hiện phép tính");
                textBox1.Clear();
                btn1.Focus();
            }
        }
        private void btnTru_Click(object sender, EventArgs e)
        {
            soThuNhat = int.Parse(textBox1.Text);
            operation = "-";
            isOperationPerformed = true;
            textBox1.Clear();
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            soThuNhat = int.Parse(textBox1.Text);
            operation = "*";
            isOperationPerformed = true;
            textBox1.Clear();
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            soThuNhat = int.Parse(textBox1.Text);
            operation = "/";
            isOperationPerformed = true;
            textBox1.Clear();
        }
    }
}
