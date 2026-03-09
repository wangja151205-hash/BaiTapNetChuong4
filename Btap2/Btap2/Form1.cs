using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Btap2
{
    public partial class Form1 : Form
    {
        int[] a;
        int n;
        Random rd = new Random();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out n) || n <= 0)
            {
                MessageBox.Show("Vui lòng nhập một số nguyên hợp lệ.");
                textBox1.Focus();
                return;
            }
            a = new int[n];
            label2.Text = "";
            for (int i = 0; i < n; i++)
            {
                a[i] = rd.Next(1, 101);
                label2.Text += a[i] + " ";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int tong = 0;
            for (int i = 0; i < n; i++)
            {
                {
                    tong += a[i];
                }
                label3.Text = "Tổng các phần tử trong mảng là: " + tong;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int[] b = (int[])a.Clone();
            Array.Sort(b);
            label4.Text = "Mảng sau khi sắp xếp: ";
            for (int i = 0; i < n; i++)
            {
                label4.Text += b[i] + " ";
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            label2.Text = "";
            label3.Text = "";
            label4.Text = "";
            textBox1.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
} 
