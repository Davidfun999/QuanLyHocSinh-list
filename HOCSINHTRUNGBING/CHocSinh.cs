using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HOCSINHTRUNGBING
{
    [Serializable]
    internal class CHocSinh
    {
        private string maHocSinh;
        private string tenHocSinh;
        private DateTime ngaySinh;
        private string diaChi;
        private string gioiTinh;
        private double diemToan;
        private double diemVan;

        public CHocSinh()
        {
            this.maHocSinh = "";
            this.tenHocSinh = "";
            this.ngaySinh = DateTime.Now;
            this.diaChi = "";
            this.gioiTinh = "";
            this.diemToan = 0.0;
            this.diemVan = 0.0;
        }

        public CHocSinh(string maHocSinh, string tenHocSinh, DateTime ngaySinh, string diaChi, string gioiTinh, double diemToan, double diemVan)
        {
            this.maHocSinh = maHocSinh;
            this.tenHocSinh = tenHocSinh;
            this.ngaySinh = ngaySinh;
            this.diaChi = diaChi;
            this.gioiTinh = gioiTinh;
            this.diemToan = diemToan;
            this.diemVan = diemVan;
        }


        public string MaHocSinh
        {
            get { return maHocSinh; }
            set { maHocSinh = value; }
        }
        public string TenHocSinh
        {
            get { return tenHocSinh; }
            set { tenHocSinh = value; }
        }
        public string DiaChi
        {
            get { return diaChi; }
            set { diaChi = value; }
        }

        public string GioiTinh
        {
            get { return gioiTinh; }
            set { gioiTinh = value; }
        }

        public DateTime NgaySinh
        {
            get { return ngaySinh; }
            set { ngaySinh = value; }
        }
        public double DiemToan
        {
            get { return diemToan; }
            set { diemToan = value; }
        }
        public double DiemVan
        {
            get { return diemVan; }
            set { diemVan = value; }
        }
        public double DiemTrungBinh
        {
            get { return TinhDiemTrungBinh(); }
        }
        public string Loai
        {
            get { return TinhLoai(); }
        }
        public double TinhDiemTrungBinh()
        {
            return (diemToan + diemVan) / 2;
        }
        public string TinhLoai()
        {
            double dtb = TinhDiemTrungBinh();
            if (dtb >= 8)
                return "Giỏi";
            else if (dtb >= 6.5)
                return "Khá";
            else if (dtb >= 5)
                return "Trung Bình";
            else
                return "Yếu";
        }

    }
}
