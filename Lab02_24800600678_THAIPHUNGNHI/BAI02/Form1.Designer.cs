namespace BAI02
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            txtHoVaTen = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            rdoNam = new RadioButton();
            rdoNu = new RadioButton();
            label6 = new Label();
            txtDiemTB = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            groupBox1 = new GroupBox();
            lblTongSo = new Label();
            txtMaSV = new TextBox();
            dgvKetQua = new DataGridView();
            btnLamMoi = new Button();
            btnXoa = new Button();
            btnCapNhat = new Button();
            btnThem = new Button();
            cboKhoa = new ComboBox();
            label8 = new Label();
            label7 = new Label();
            txtTimKiem = new TextBox();
            clĐIỂMTB = new DataGridViewTextBoxColumn();
            clKHOA = new DataGridViewTextBoxColumn();
            clGIOITINH = new DataGridViewTextBoxColumn();
            clNGAYSINH = new DataGridViewTextBoxColumn();
            clHoVATEN = new DataGridViewTextBoxColumn();
            colMSSV = new DataGridViewTextBoxColumn();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 39);
            label1.Name = "label1";
            label1.Size = new Size(44, 15);
            label1.TabIndex = 0;
            label1.Text = "Mã sv :";
            label1.Click += MASV_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(243, 39);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 0;
            label2.Text = "Họ và Tên :";
            label2.Click += HoVATen_Click;
            // 
            // txtHoVaTen
            // 
            txtHoVaTen.Location = new Point(315, 36);
            txtHoVaTen.Name = "txtHoVaTen";
            txtHoVaTen.Size = new Size(165, 23);
            txtHoVaTen.TabIndex = 1;
            txtHoVaTen.Click += txtHoVaTen_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(42, 100);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 0;
            label3.Text = "Ngày sinh :";
            label3.Click += NgaySinh_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 156);
            label4.Name = "label4";
            label4.Size = new Size(40, 15);
            label4.TabIndex = 0;
            label4.Text = "Khoa :";
            label4.Click += khoa_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(242, 100);
            label5.Name = "label5";
            label5.Size = new Size(61, 15);
            label5.TabIndex = 0;
            label5.Text = "Giới tính : ";
            label5.Click += GioiTinh_Click;
            // 
            // rdoNam
            // 
            rdoNam.AutoSize = true;
            rdoNam.Location = new Point(309, 98);
            rdoNam.Name = "rdoNam";
            rdoNam.Size = new Size(51, 19);
            rdoNam.TabIndex = 3;
            rdoNam.TabStop = true;
            rdoNam.Text = "Nam";
            rdoNam.UseVisualStyleBackColor = true;
            rdoNam.CheckedChanged += radioButton2_CheckedChanged;
            rdoNam.Click += rdoNam_Click;
            // 
            // rdoNu
            // 
            rdoNu.AutoSize = true;
            rdoNu.Location = new Point(380, 97);
            rdoNu.Name = "rdoNu";
            rdoNu.Size = new Size(41, 19);
            rdoNu.TabIndex = 3;
            rdoNu.TabStop = true;
            rdoNu.Text = "Nữ";
            rdoNu.UseVisualStyleBackColor = true;
            rdoNu.CheckedChanged += radioButton2_CheckedChanged;
            rdoNu.Click += rdoNu_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(441, 98);
            label6.Name = "label6";
            label6.Size = new Size(58, 15);
            label6.TabIndex = 0;
            label6.Text = "Điểm TB :";
            label6.Click += DiemTB_Click;
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(505, 92);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(100, 23);
            txtDiemTB.TabIndex = 1;
            txtDiemTB.Click += txtDiemTB_Click;
            txtDiemTB.TextChanged += textBox5_TextChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Format = DateTimePickerFormat.Short;
            dateTimePicker1.Location = new Point(114, 96);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(100, 23);
            dateTimePicker1.TabIndex = 4;
            dateTimePicker1.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            dateTimePicker1.ValueChanged += dateTimePicker1_ValueChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblTongSo);
            groupBox1.Controls.Add(txtMaSV);
            groupBox1.Controls.Add(dgvKetQua);
            groupBox1.Controls.Add(btnLamMoi);
            groupBox1.Controls.Add(btnXoa);
            groupBox1.Controls.Add(btnCapNhat);
            groupBox1.Controls.Add(btnThem);
            groupBox1.Controls.Add(cboKhoa);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(rdoNu);
            groupBox1.Controls.Add(rdoNam);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(txtTimKiem);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtDiemTB);
            groupBox1.Controls.Add(txtHoVaTen);
            groupBox1.Controls.Add(label6);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(834, 500);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Thông tin sinh viên ";
            groupBox1.Enter += groupBox1_Enter_1;
            // 
            // lblTongSo
            // 
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(145, 473);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(16, 15);
            lblTongSo.TabIndex = 9;
            lblTongSo.Text = "...";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(91, 37);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(100, 23);
            txtMaSV.TabIndex = 8;
            // 
            // dgvKetQua
            // 
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKetQua.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKetQua.Columns.AddRange(new DataGridViewColumn[] { colMSSV, clHoVATEN, clNGAYSINH, clGIOITINH, clKHOA, clĐIỂMTB });
            dgvKetQua.Location = new Point(30, 309);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.Size = new Size(653, 148);
            dgvKetQua.TabIndex = 7;
            dgvKetQua.CellContentClick += dgvKetQua_CellContentClick;
            // 
            // btnLamMoi
            // 
            btnLamMoi.BackColor = Color.DarkOrange;
            btnLamMoi.Location = new Point(366, 209);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(75, 36);
            btnLamMoi.TabIndex = 6;
            btnLamMoi.Text = "Làm Mới";
            btnLamMoi.UseVisualStyleBackColor = false;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.DarkOrange;
            btnXoa.Location = new Point(275, 209);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(75, 36);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnCapNhat
            // 
            btnCapNhat.BackColor = Color.DarkOrange;
            btnCapNhat.Location = new Point(177, 209);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(75, 36);
            btnCapNhat.TabIndex = 6;
            btnCapNhat.Text = "Cập Nhật";
            btnCapNhat.UseVisualStyleBackColor = false;
            btnCapNhat.Click += btnCapNhat_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.DarkOrange;
            btnThem.Location = new Point(86, 209);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(75, 36);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // cboKhoa
            // 
            cboKhoa.FormattingEnabled = true;
            cboKhoa.Items.AddRange(new object[] { "Công Nghệ Thông Tin", "Kế Toán ", "Maketting", "Quản Trị Kinh Doanh" });
            cboKhoa.Location = new Point(93, 153);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(121, 23);
            cboKhoa.TabIndex = 5;
            cboKhoa.Click += lbKhoa_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(30, 472);
            label8.Name = "label8";
            label8.Size = new Size(106, 15);
            label8.TabIndex = 0;
            label8.Text = "Tổng số sinh viên :";
            label8.Click += timkiem_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(30, 271);
            label7.Name = "label7";
            label7.Size = new Size(64, 15);
            label7.TabIndex = 0;
            label7.Text = "Tìm Kiếm :";
            label7.Click += timkiem_Click;
            // 
            // txtTimKiem
            // 
            txtTimKiem.Location = new Point(100, 268);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(449, 23);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.Click += txtTimKiem_Click;
            txtTimKiem.TextChanged += textBox1_TextChanged;
            // 
            // clĐIỂMTB
            // 
            clĐIỂMTB.HeaderText = "Điểm TB";
            clĐIỂMTB.Name = "clĐIỂMTB";
            // 
            // clKHOA
            // 
            clKHOA.HeaderText = "Khoa";
            clKHOA.Name = "clKHOA";
            // 
            // clGIOITINH
            // 
            clGIOITINH.HeaderText = "Giới Tính";
            clGIOITINH.Name = "clGIOITINH";
            // 
            // clNGAYSINH
            // 
            clNGAYSINH.HeaderText = "Ngày Sinh";
            clNGAYSINH.Name = "clNGAYSINH";
            // 
            // clHoVATEN
            // 
            clHoVATEN.HeaderText = "Họ Và Tên";
            clHoVATEN.Name = "clHoVATEN";
            // 
            // colMSSV
            // 
            colMSSV.HeaderText = "MÃ SV";
            colMSSV.Name = "colMSSV";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(931, 551);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtHoVaTen;
        private Label label3;
        private Label label4;
        private Label label5;
        private RadioButton rdoNam;
        private RadioButton rdoNu;
        private Label label6;
        private TextBox txtDiemTB;
        private DateTimePicker dateTimePicker1;
        private GroupBox groupBox1;
        private ComboBox cboKhoa;
        private Button btnThem;
        private DataGridView dgvKetQua;
        private Button btnLamMoi;
        private Button btnXoa;
        private Button btnCapNhat;
        private Label label7;
        private TextBox txtTimKiem;
        private Label label8;
        private TextBox txtMaSV;
        private Label lblTongSo;
        private DataGridViewTextBoxColumn colMSSV;
        private DataGridViewTextBoxColumn clHoVATEN;
        private DataGridViewTextBoxColumn clNGAYSINH;
        private DataGridViewTextBoxColumn clGIOITINH;
        private DataGridViewTextBoxColumn clKHOA;
        private DataGridViewTextBoxColumn clĐIỂMTB;
    }
}
