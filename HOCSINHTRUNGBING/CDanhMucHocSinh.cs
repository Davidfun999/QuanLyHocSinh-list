using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace HOCSINHTRUNGBING
{
    internal class CDanhMucHocSinh
    {
        private List<CHocSinh> danhSachHocSinh;
        public CDanhMucHocSinh()
        {
            danhSachHocSinh = new List<CHocSinh>();
        }
        public CDanhMucHocSinh(List<CHocSinh> danhSachHocSinh)
        {
            this.danhSachHocSinh = danhSachHocSinh;
        }
        public List<CHocSinh> DanhSachHocSinh
        {
            get { return danhSachHocSinh; }
            set { danhSachHocSinh = value; }
        }
        public bool TimHocSinh(string maHocSinh)
        {
            foreach (CHocSinh hs in DanhSachHocSinh)
            {
                if (hs.MaHocSinh.Equals(maHocSinh))
                {
                    return true;
                }
            }
            return false;
        }
        public bool ThemHocSinh(CHocSinh hocSinh) {
            if (TimHocSinh(hocSinh.MaHocSinh))
            {
                return false;
            }
            else
            {
                this.DanhSachHocSinh.Add(hocSinh);
                return true;
            }
        
        }
        public bool SuaHocSinh(CHocSinh hocSinh,int viTri)
        {
            this.DanhSachHocSinh[viTri] = hocSinh;
            return true;
        }

        public bool XoaHocSinh(int viTri)
        {
            this.DanhSachHocSinh.RemoveAt(viTri);
            return true;
        }
        public bool docFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Open);
                BinaryFormatter bf = new BinaryFormatter();
                this.DanhSachHocSinh = (List<CHocSinh>)bf.Deserialize(fs);
                fs.Close();
                return true;
            }
            catch(Exception err)
            {
                return false;
            }
        }
        public bool ghiFile(string tenFile)
        {
            try
            {
                FileStream fs = new FileStream(tenFile, FileMode.Create);
                BinaryFormatter bf = new BinaryFormatter();
                bf.Serialize(fs, this.DanhSachHocSinh);
                fs.Close();
                return true;
            }
            catch(Exception err)
            {
                return false;
            }
        }
        public List<CHocSinh> TimTheoLoai(string loai)
        {
            List<CHocSinh> kq = new List<CHocSinh>();
            foreach(CHocSinh hs in this.DanhSachHocSinh)
            {
                if (hs.Loai.Equals(loai))
                {
                    kq.Add(hs);
                }
            }
            return kq;
        }

        public List<CHocSinh> TimTheoDiemTrungBinh(double diemTB)
        {
            List<CHocSinh> kq = new List<CHocSinh>();
            foreach (CHocSinh hs in this.DanhSachHocSinh)
            {
                if (hs.DiemTrungBinh >= diemTB)
                {
                    kq.Add(hs);
                }
            }
            return kq;
        } 
        public List<CHocSinh> TimHocSinhCoDiemTrungBinhCaoNhat()
        {
            double maxDiemTB = this.DanhSachHocSinh.Max(hs => hs.DiemTrungBinh);
            List<CHocSinh> kq = new List<CHocSinh>();
            foreach (CHocSinh hs in this.DanhSachHocSinh)
            {
                if (hs.DiemTrungBinh == maxDiemTB)
                {
                    kq.Add(hs);
                }
            }
            return kq;
        }
        
    }
}
