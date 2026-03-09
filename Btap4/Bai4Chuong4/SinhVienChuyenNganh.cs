using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai4Chuong4
{
    internal class SinhVienChuyenNganh : SinhVien
    {
        private string chuyenNganh { get; set; }
        private double diemTrungBinh { get; set; }
        public SinhVienChuyenNganh() : base()
        {
            chuyenNganh = "";
            diemTrungBinh = 0;
        }
        public SinhVienChuyenNganh(string ma, string ten, DateTime ngaysinh, string chuyennganh, double dtb) : base(ma, ten, ngaysinh)
        {
            this.chuyenNganh = chuyennganh;
            this.diemTrungBinh = dtb;
        }
        public string XepLoai()
        {
            if (diemTrungBinh >= 8) return "Giỏi";
            if (diemTrungBinh >= 7) return "Khá";
            if (diemTrungBinh >= 5) return "Trung bình";
            else return "Yếu";
        }
        public override string getInfo()
        {
            return base.getInfo() + 
                $"\nChuyên ngành: {chuyenNganh}" +
                $"\nĐiểm trung bình: {diemTrungBinh}" +
                $"\nXếp loại: {XepLoai()}" ;
        }
    }
}
