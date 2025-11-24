namespace HOCSINHTRUNGBING
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnXoa = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtMaHocSinh = new System.Windows.Forms.TextBox();
            this.txtTenHocSinh = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSua = new System.Windows.Forms.Button();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.txtDiemToan = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnDocFile = new System.Windows.Forms.Button();
            this.txtDiemVan = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnGhiFile = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbtNu = new System.Windows.Forms.RadioButton();
            this.rbtNam = new System.Windows.Forms.RadioButton();
            this.dgvDanhSachHocSinh = new System.Windows.Forms.DataGridView();
            this.MaHS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TenHS = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NgaySinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.GioiTinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiaChi = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiemToan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiemVan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DiemTrungBinh = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Loai = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label7 = new System.Windows.Forms.Label();
            this.txtTimTheoLoai = new System.Windows.Forms.TextBox();
            this.btnTimTheoLoai = new System.Windows.Forms.Button();
            this.btnTimTheoDiemTrungBinh = new System.Windows.Forms.Button();
            this.txtTimTheoDiemTrungBinh = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTimHocSinhDiemTrungBinhCaoNhat = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachHocSinh)).BeginInit();
            this.SuspendLayout();
            // 
            // btnXoa
            // 
            this.btnXoa.Location = new System.Drawing.Point(645, 38);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 23);
            this.btnXoa.TabIndex = 0;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(70, 42);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Mã Học Sinh";
            // 
            // txtMaHocSinh
            // 
            this.txtMaHocSinh.Location = new System.Drawing.Point(168, 39);
            this.txtMaHocSinh.Name = "txtMaHocSinh";
            this.txtMaHocSinh.Size = new System.Drawing.Size(428, 22);
            this.txtMaHocSinh.TabIndex = 2;
            this.txtMaHocSinh.Text = "DH52302337";
            // 
            // txtTenHocSinh
            // 
            this.txtTenHocSinh.Location = new System.Drawing.Point(168, 96);
            this.txtTenHocSinh.Name = "txtTenHocSinh";
            this.txtTenHocSinh.Size = new System.Drawing.Size(428, 22);
            this.txtTenHocSinh.TabIndex = 5;
            this.txtTenHocSinh.Text = "Chu Phú Quốc Vương";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(70, 99);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Tên Học Sinh";
            // 
            // btnSua
            // 
            this.btnSua.Location = new System.Drawing.Point(645, 95);
            this.btnSua.Name = "btnSua";
            this.btnSua.Size = new System.Drawing.Size(75, 23);
            this.btnSua.TabIndex = 3;
            this.btnSua.Text = "Sửa";
            this.btnSua.UseVisualStyleBackColor = true;
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(168, 277);
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(428, 22);
            this.txtDiaChi.TabIndex = 8;
            this.txtDiaChi.Text = "Thôn 2, Xã Đông, Kbang, Gia Lai";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(70, 280);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(49, 16);
            this.label3.TabIndex = 7;
            this.label3.Text = "Địa Chỉ";
            // 
            // btnThem
            // 
            this.btnThem.Location = new System.Drawing.Point(645, 147);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(75, 23);
            this.btnThem.TabIndex = 6;
            this.btnThem.Text = "Thêm";
            this.btnThem.UseVisualStyleBackColor = true;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtDiemToan
            // 
            this.txtDiemToan.Location = new System.Drawing.Point(168, 336);
            this.txtDiemToan.Name = "txtDiemToan";
            this.txtDiemToan.Size = new System.Drawing.Size(88, 22);
            this.txtDiemToan.TabIndex = 11;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(70, 339);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(73, 16);
            this.label4.TabIndex = 10;
            this.label4.Text = "Điểm Toán";
            // 
            // btnDocFile
            // 
            this.btnDocFile.Location = new System.Drawing.Point(645, 204);
            this.btnDocFile.Name = "btnDocFile";
            this.btnDocFile.Size = new System.Drawing.Size(75, 23);
            this.btnDocFile.TabIndex = 9;
            this.btnDocFile.Text = "Đọc File";
            this.btnDocFile.UseVisualStyleBackColor = true;
            this.btnDocFile.Click += new System.EventHandler(this.btnDocFile_Click_1);
            // 
            // txtDiemVan
            // 
            this.txtDiemVan.Location = new System.Drawing.Point(508, 339);
            this.txtDiemVan.Name = "txtDiemVan";
            this.txtDiemVan.Size = new System.Drawing.Size(88, 22);
            this.txtDiemVan.TabIndex = 14;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(410, 342);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 16);
            this.label5.TabIndex = 13;
            this.label5.Text = "Điểm Văn";
            // 
            // btnGhiFile
            // 
            this.btnGhiFile.Location = new System.Drawing.Point(645, 265);
            this.btnGhiFile.Name = "btnGhiFile";
            this.btnGhiFile.Size = new System.Drawing.Size(75, 23);
            this.btnGhiFile.TabIndex = 12;
            this.btnGhiFile.Text = "Ghi File";
            this.btnGhiFile.UseVisualStyleBackColor = true;
            this.btnGhiFile.Click += new System.EventHandler(this.btnGhiFile_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(71, 225);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Ngày Sinh";
            // 
            // dtpNgaySinh
            // 
            this.dtpNgaySinh.Location = new System.Drawing.Point(169, 221);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.Size = new System.Drawing.Size(427, 22);
            this.dtpNgaySinh.TabIndex = 16;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rbtNu);
            this.groupBox1.Controls.Add(this.rbtNam);
            this.groupBox1.Location = new System.Drawing.Point(73, 133);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(523, 62);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Giới Tính";
            // 
            // rbtNu
            // 
            this.rbtNu.AutoSize = true;
            this.rbtNu.Location = new System.Drawing.Point(277, 21);
            this.rbtNu.Name = "rbtNu";
            this.rbtNu.Size = new System.Drawing.Size(45, 20);
            this.rbtNu.TabIndex = 1;
            this.rbtNu.TabStop = true;
            this.rbtNu.Text = "Nữ";
            this.rbtNu.UseVisualStyleBackColor = true;
            // 
            // rbtNam
            // 
            this.rbtNam.AutoSize = true;
            this.rbtNam.Location = new System.Drawing.Point(95, 21);
            this.rbtNam.Name = "rbtNam";
            this.rbtNam.Size = new System.Drawing.Size(57, 20);
            this.rbtNam.TabIndex = 0;
            this.rbtNam.TabStop = true;
            this.rbtNam.Text = "Nam";
            this.rbtNam.UseVisualStyleBackColor = true;
            // 
            // dgvDanhSachHocSinh
            // 
            this.dgvDanhSachHocSinh.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDanhSachHocSinh.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.MaHS,
            this.TenHS,
            this.NgaySinh,
            this.GioiTinh,
            this.DiaChi,
            this.DiemToan,
            this.DiemVan,
            this.DiemTrungBinh,
            this.Loai});
            this.dgvDanhSachHocSinh.Location = new System.Drawing.Point(220, 416);
            this.dgvDanhSachHocSinh.Name = "dgvDanhSachHocSinh";
            this.dgvDanhSachHocSinh.RowHeadersWidth = 51;
            this.dgvDanhSachHocSinh.RowTemplate.Height = 24;
            this.dgvDanhSachHocSinh.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDanhSachHocSinh.Size = new System.Drawing.Size(1185, 213);
            this.dgvDanhSachHocSinh.TabIndex = 18;
            this.dgvDanhSachHocSinh.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDanhSachHocSinh_CellClick);
            // 
            // MaHS
            // 
            this.MaHS.DataPropertyName = "MaHocSinh";
            this.MaHS.HeaderText = "Mã Học Sinh";
            this.MaHS.MinimumWidth = 6;
            this.MaHS.Name = "MaHS";
            this.MaHS.Width = 125;
            // 
            // TenHS
            // 
            this.TenHS.DataPropertyName = "TenHocSinh";
            this.TenHS.HeaderText = "Tên Học Sinh";
            this.TenHS.MinimumWidth = 6;
            this.TenHS.Name = "TenHS";
            this.TenHS.Width = 125;
            // 
            // NgaySinh
            // 
            this.NgaySinh.DataPropertyName = "NgaySinh";
            this.NgaySinh.HeaderText = "Ngày Sinh";
            this.NgaySinh.MinimumWidth = 6;
            this.NgaySinh.Name = "NgaySinh";
            this.NgaySinh.Width = 125;
            // 
            // GioiTinh
            // 
            this.GioiTinh.DataPropertyName = "GioiTinh";
            this.GioiTinh.HeaderText = "Giới Tính";
            this.GioiTinh.MinimumWidth = 6;
            this.GioiTinh.Name = "GioiTinh";
            this.GioiTinh.Width = 125;
            // 
            // DiaChi
            // 
            this.DiaChi.DataPropertyName = "DiaChi";
            this.DiaChi.HeaderText = "Địa Chỉ";
            this.DiaChi.MinimumWidth = 6;
            this.DiaChi.Name = "DiaChi";
            this.DiaChi.Width = 125;
            // 
            // DiemToan
            // 
            this.DiemToan.DataPropertyName = "DiemToan";
            this.DiemToan.HeaderText = "Điểm Toán";
            this.DiemToan.MinimumWidth = 6;
            this.DiemToan.Name = "DiemToan";
            this.DiemToan.Width = 125;
            // 
            // DiemVan
            // 
            this.DiemVan.DataPropertyName = "DiemVan";
            this.DiemVan.HeaderText = "Điểm Văn";
            this.DiemVan.MinimumWidth = 6;
            this.DiemVan.Name = "DiemVan";
            this.DiemVan.Width = 125;
            // 
            // DiemTrungBinh
            // 
            this.DiemTrungBinh.DataPropertyName = "DiemTrungBinh";
            this.DiemTrungBinh.HeaderText = "Điểm Trung Bình";
            this.DiemTrungBinh.MinimumWidth = 6;
            this.DiemTrungBinh.Name = "DiemTrungBinh";
            this.DiemTrungBinh.Width = 125;
            // 
            // Loai
            // 
            this.Loai.DataPropertyName = "Loai";
            this.Loai.HeaderText = "Loại";
            this.Loai.MinimumWidth = 6;
            this.Loai.Name = "Loai";
            this.Loai.Width = 125;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(847, 45);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(151, 16);
            this.label7.TabIndex = 19;
            this.label7.Text = "Tìm Học Sinh Theo Loại";
            // 
            // txtTimTheoLoai
            // 
            this.txtTimTheoLoai.Location = new System.Drawing.Point(1031, 39);
            this.txtTimTheoLoai.Name = "txtTimTheoLoai";
            this.txtTimTheoLoai.Size = new System.Drawing.Size(374, 22);
            this.txtTimTheoLoai.TabIndex = 20;
            // 
            // btnTimTheoLoai
            // 
            this.btnTimTheoLoai.Location = new System.Drawing.Point(1442, 35);
            this.btnTimTheoLoai.Name = "btnTimTheoLoai";
            this.btnTimTheoLoai.Size = new System.Drawing.Size(75, 23);
            this.btnTimTheoLoai.TabIndex = 21;
            this.btnTimTheoLoai.Text = "Tìm";
            this.btnTimTheoLoai.UseVisualStyleBackColor = true;
            this.btnTimTheoLoai.Click += new System.EventHandler(this.btnTimTheoLoai_Click);
            // 
            // btnTimTheoDiemTrungBinh
            // 
            this.btnTimTheoDiemTrungBinh.Location = new System.Drawing.Point(1442, 92);
            this.btnTimTheoDiemTrungBinh.Name = "btnTimTheoDiemTrungBinh";
            this.btnTimTheoDiemTrungBinh.Size = new System.Drawing.Size(75, 23);
            this.btnTimTheoDiemTrungBinh.TabIndex = 24;
            this.btnTimTheoDiemTrungBinh.Text = "Tìm";
            this.btnTimTheoDiemTrungBinh.UseVisualStyleBackColor = true;
            this.btnTimTheoDiemTrungBinh.Click += new System.EventHandler(this.btnTimTheoDiemTrungBinh_Click);
            // 
            // txtTimTheoDiemTrungBinh
            // 
            this.txtTimTheoDiemTrungBinh.Location = new System.Drawing.Point(1031, 96);
            this.txtTimTheoDiemTrungBinh.Name = "txtTimTheoDiemTrungBinh";
            this.txtTimTheoDiemTrungBinh.Size = new System.Drawing.Size(374, 22);
            this.txtTimTheoDiemTrungBinh.TabIndex = 23;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(776, 102);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(222, 16);
            this.label8.TabIndex = 22;
            this.label8.Text = "Tìm Học Sinh Theo điểm Trung Bình";
            // 
            // btnTimHocSinhDiemTrungBinhCaoNhat
            // 
            this.btnTimHocSinhDiemTrungBinhCaoNhat.Location = new System.Drawing.Point(834, 172);
            this.btnTimHocSinhDiemTrungBinhCaoNhat.Name = "btnTimHocSinhDiemTrungBinhCaoNhat";
            this.btnTimHocSinhDiemTrungBinhCaoNhat.Size = new System.Drawing.Size(75, 23);
            this.btnTimHocSinhDiemTrungBinhCaoNhat.TabIndex = 30;
            this.btnTimHocSinhDiemTrungBinhCaoNhat.Text = "Tìm";
            this.btnTimHocSinhDiemTrungBinhCaoNhat.UseVisualStyleBackColor = true;
            this.btnTimHocSinhDiemTrungBinhCaoNhat.Click += new System.EventHandler(this.btnTimHocSinhDiemTrungBinhCaoNhat_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(757, 146);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(241, 16);
            this.label10.TabIndex = 28;
            this.label10.Text = "Học Sinh Có Điểm Trung Bình Cao Nhất";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1645, 669);
            this.Controls.Add(this.btnTimHocSinhDiemTrungBinhCaoNhat);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.btnTimTheoDiemTrungBinh);
            this.Controls.Add(this.txtTimTheoDiemTrungBinh);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnTimTheoLoai);
            this.Controls.Add(this.txtTimTheoLoai);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.dgvDanhSachHocSinh);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dtpNgaySinh);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtDiemVan);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.btnGhiFile);
            this.Controls.Add(this.txtDiemToan);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnDocFile);
            this.Controls.Add(this.txtDiaChi);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.txtTenHocSinh);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnSua);
            this.Controls.Add(this.txtMaHocSinh);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnXoa);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDanhSachHocSinh)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaHocSinh;
        private System.Windows.Forms.TextBox txtTenHocSinh;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.TextBox txtDiemToan;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnDocFile;
        private System.Windows.Forms.TextBox txtDiemVan;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnGhiFile;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbtNu;
        private System.Windows.Forms.RadioButton rbtNam;
        private System.Windows.Forms.DataGridView dgvDanhSachHocSinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaHS;
        private System.Windows.Forms.DataGridViewTextBoxColumn TenHS;
        private System.Windows.Forms.DataGridViewTextBoxColumn NgaySinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn GioiTinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiaChi;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemToan;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemVan;
        private System.Windows.Forms.DataGridViewTextBoxColumn DiemTrungBinh;
        private System.Windows.Forms.DataGridViewTextBoxColumn Loai;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtTimTheoLoai;
        private System.Windows.Forms.Button btnTimTheoLoai;
        private System.Windows.Forms.Button btnTimTheoDiemTrungBinh;
        private System.Windows.Forms.TextBox txtTimTheoDiemTrungBinh;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnTimHocSinhDiemTrungBinhCaoNhat;
        private System.Windows.Forms.Label label10;
    }
}

