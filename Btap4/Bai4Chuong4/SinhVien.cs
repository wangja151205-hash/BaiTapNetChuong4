using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4Chuong4
{
    internal class SinhVien
    {
        private string maSV { get; set; }
        private string hoTen { get; set; }
        private DateTime ngaySinh { get; set; }
        public SinhVien()
        {
            maSV = "";
            hoTen = "";
            ngaySinh = DateTime.Now;
        }
        public SinhVien(string masv, string hoten, DateTime ngaysinh)
        {
            this.maSV = masv;
            this.hoTen = hoten;
            this.ngaySinh = ngaysinh;
        }
        public virtual string getInfo()
        {
            return
                $"\nMã sinh viên: {maSV}" +
                $"\nHọ và tên: {hoTen}" +
                $"\nNgày sinh: {ngaySinh}";
        }
    }
}
