using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HOCSINHTRUNGBING
{

    public partial class Form1 : Form
    {
        private CDanhMucHocSinh danhMucHocSinh = new CDanhMucHocSinh();
        private int viTri = 0;

        public Form1()
        {
            InitializeComponent();
        }



        private void btnThem_Click(object sender, EventArgs e)
        {
            string maHocSinh = txtMaHocSinh.Text;
            string tenHocSinh = txtTenHocSinh.Text;
            string diaChi = txtDiaChi.Text;
            string gioiTinh = null;
            if (rbtNam.Checked == true)
            {
                gioiTinh = "Nam";
            }
            else if (rbtNu.Checked)
            {
                gioiTinh = "Nữ";
            }
            DateTime ngaySinh = dtpNgaySinh.Value;
            double diemToan = double.Parse(txtDiemToan.Text);
            double diemVan = double.Parse(txtDiemVan.Text);
            CHocSinh hocSinh = new CHocSinh(maHocSinh, tenHocSinh, ngaySinh, diaChi, gioiTinh, diemToan, diemVan);
            bool ketqua = danhMucHocSinh.ThemHocSinh(hocSinh);
            if (ketqua)
            {
                MessageBox.Show("Thêm học sinh thành công!");
                HienThiDanhMucHocSinh(dgvDanhSachHocSinh, danhMucHocSinh.DanhSachHocSinh);
            }
            else
            {
                MessageBox.Show("Thêm học sinh thất bại! Mã học sinh đã tồn tại.");

            }
        }
        private void HienThiDanhMucHocSinh(DataGridView dgvDanhSachHocSinh, List<CHocSinh> ds)
        {
            dgvDanhSachHocSinh.DataSource = ds.ToList();
        }

        private void dgvDanhSachHocSinh_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                viTri = e.RowIndex;

                // Kiểm tra xem người dùng có click vào dòng hợp lệ không (tránh click vào tiêu đề cột)
                if (viTri >= 0 && viTri < danhMucHocSinh.DanhSachHocSinh.Count)
                {
                    // --- SỬA Ở ĐÂY ---
                    // Lấy học sinh từ danh sách theo vị trí, KHÔNG tạo mới (new)
                    CHocSinh hocSinh = danhMucHocSinh.DanhSachHocSinh[viTri];
                    // -----------------

                    txtMaHocSinh.Text = hocSinh.MaHocSinh;
                    txtTenHocSinh.Text = hocSinh.TenHocSinh;
                    dtpNgaySinh.Value = hocSinh.NgaySinh;
                    txtDiaChi.Text = hocSinh.DiaChi;

                    // Xử lý giới tính
                    string gioiTinh = hocSinh.GioiTinh;
                    if (gioiTinh == "Nam")
                    {
                        rbtNam.Checked = true;
                    }
                    else if (gioiTinh == "Nữ") // Lưu ý chữ "Nữ" phải khớp với lúc lưu
                    {
                        rbtNu.Checked = true;
                    }

                    txtDiemToan.Text = hocSinh.DiemToan.ToString();
                    txtDiemVan.Text = hocSinh.DiemVan.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa học sinh này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool ketqua = danhMucHocSinh.XoaHocSinh(viTri);
                if (ketqua == true)
                {
                    MessageBox.Show("Xóa học sinh thành công!");
                    HienThiDanhMucHocSinh(dgvDanhSachHocSinh, danhMucHocSinh.DanhSachHocSinh);
                }
                else
                {
                    MessageBox.Show("Xóa học sinh thất bại!");
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            int viTri = dgvDanhSachHocSinh.CurrentCell.RowIndex;
            CHocSinh hocSinh = new CHocSinh();
            hocSinh.MaHocSinh = txtMaHocSinh.Text;
            hocSinh.TenHocSinh = txtTenHocSinh.Text;
            hocSinh.NgaySinh = dtpNgaySinh.Value;
            hocSinh.DiaChi = txtDiaChi.Text;
            string gioiTinh = null;
            if (rbtNam.Checked == true)
            {
                gioiTinh = "Nam";
            }
            else if (rbtNu.Checked)
            {
                gioiTinh = "Nữ";
            }

            hocSinh.GioiTinh = gioiTinh;
            hocSinh.DiemToan = double.Parse(txtDiemToan.Text);
            hocSinh.DiemVan = double.Parse(txtDiemVan.Text);
            bool ketqua = danhMucHocSinh.SuaHocSinh(hocSinh, viTri);
            if (ketqua == true)
            {
                MessageBox.Show("Sửa học sinh thành công!");
                HienThiDanhMucHocSinh(dgvDanhSachHocSinh, danhMucHocSinh.DanhSachHocSinh);
            }
            else
            {
                MessageBox.Show("Sửa học sinh thất bại!");
            }
        }

        private void btnGhiFile_Click(object sender, EventArgs e)
        {
            if (danhMucHocSinh.ghiFile("DanhSachHocSinh.data") == true)
            {
                MessageBox.Show("Ghi file thành công!");
            }
            else
            {
                MessageBox.Show("Ghi file thất bại!");
            }
        }


        private void btnDocFile_Click_1(object sender, EventArgs e)
        {
            if (danhMucHocSinh.docFile("DanhSachHocSinh.data") == true)
            {
                MessageBox.Show("Đọc file thành công!");
                HienThiDanhMucHocSinh(dgvDanhSachHocSinh, danhMucHocSinh.DanhSachHocSinh);
            }
            else
            {
                MessageBox.Show("Đọc file thất bại!");
            }
        }

        private void btnTimTheoLoai_Click(object sender, EventArgs e)
        {
            List<CHocSinh> ketqua = new List<CHocSinh>();
            ketqua = danhMucHocSinh.TimTheoLoai(txtTimTheoLoai.Text);
            HienThiDanhMucHocSinh(dgvDanhSachHocSinh, ketqua);
        }

        private void btnTimTheoDiemTrungBinh_Click(object sender, EventArgs e)
        {
            List<CHocSinh> ketqua = new List<CHocSinh>();
            double diemTB = double.Parse(txtTimTheoDiemTrungBinh.Text);
            ketqua = danhMucHocSinh.TimTheoDiemTrungBinh(diemTB);
            HienThiDanhMucHocSinh(dgvDanhSachHocSinh, ketqua);
        }

        private void btnTimHocSinhDiemTrungBinhCaoNhat_Click(object sender, EventArgs e)
        {
            List<CHocSinh> ketqua = new List<CHocSinh>();
            ketqua = danhMucHocSinh.TimHocSinhCoDiemTrungBinhCaoNhat();
            HienThiDanhMucHocSinh(dgvDanhSachHocSinh, ketqua);
        }
    }
}
