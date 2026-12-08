using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BAI02
{
    public partial class Form1 : Form
    {
        private class SinhVienView
        {
            [DisplayName("Mã SV")]
            public string MaSV { get; set; } = "";

            [DisplayName("Họ và Tên")]
            public string HoTen { get; set; } = "";

            [DisplayName("Ngày sinh")]
            public string NgaySinh { get; set; } = "";

            [DisplayName("Giới tính")]
            public string GioiTinh { get; set; } = "";

            [DisplayName("Khoa")]
            public string Khoa { get; set; } = "";

            [DisplayName("Điểm TB")]
            public string DiemTB { get; set; } = "Chưa có";
        }

        private readonly List<SinhVien> danhSachSV = new List<SinhVien>();
        private bool dangSua = false;
        private string maSVDangSua = "";
        private bool daKhoiTao = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void KhoiTaoDuLieuMau()
        {
            danhSachSV.Clear();
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV001",
                HoTen = "Nguyễn Văn An",
                NgaySinh = new DateTime(2003, 5, 12),
                GioiTinh = "Nam",
                Khoa = "Công nghệ thông tin",
                DiemTB = 8.2
            });
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV002",
                HoTen = "Trần Thị Bích",
                NgaySinh = new DateTime(2003, 8, 20),
                GioiTinh = "Nữ",
                Khoa = "Quản trị kinh doanh",
                DiemTB = 7.5
            });
            danhSachSV.Add(new SinhVien
            {
                MaSV = "SV003",
                HoTen = "Lê Văn Cường",
                NgaySinh = new DateTime(2004, 1, 15),
                GioiTinh = "Nam",
                Khoa = "Kỹ thuật Công trình",
                DiemTB = null
            });
        }

        private void KhoiTaoComboBoxKhoa()
        {
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.Items.Clear();
            cboKhoa.Items.AddRange(new object[]
            {
                "Công nghệ thông tin",
                "Quản trị kinh doanh",
                "Kỹ thuật Công trình",
                "Ngôn ngữ Anh",
                "Dược"
            });
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;
        }

        private void CauHinhDataGridView()
        {
            dgvKetQua.AutoGenerateColumns = false;
            dgvKetQua.Columns.Clear(); // Xóa sạch cột cũ trên Designer để tránh nhân đôi
            dgvKetQua.RowHeadersVisible = false;
            dgvKetQua.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKetQua.MultiSelect = false;
            dgvKetQua.ReadOnly = true;
            dgvKetQua.AllowUserToAddRows = false;
            dgvKetQua.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            string[] thuocTinh = { "MaSV", "HoTen", "NgaySinh", "GioiTinh", "Khoa", "DiemTB" };
            string[] tieuDe = { "Mã SV", "Họ và Tên", "Ngày sinh", "Giới tính", "Khoa", "Điểm TB" };

            for (int i = 0; i < thuocTinh.Length; i++)
            {
                dgvKetQua.Columns.Add(new DataGridViewTextBoxColumn
                {
                    Name = thuocTinh[i],
                    HeaderText = tieuDe[i],
                    DataPropertyName = thuocTinh[i]
                });
            }
        }

        private void KhoiTaoUngDung()
        {
            if (daKhoiTao) return;
            daKhoiTao = true;

            KhoiTaoDuLieuMau();
            KhoiTaoComboBoxKhoa();
            CauHinhDataGridView();
            rdoNam.Checked = true;
            dateTimePicker1.Value = new DateTime(2000, 1, 1);
            LoadDanhSach();
        }

        private string LayMaSVTuDong(DataGridViewRow row)
        {
            if (row == null) return "";

            foreach (DataGridViewColumn col in dgvKetQua.Columns)
            {
                if (col.Name.Equals("MaSV", StringComparison.OrdinalIgnoreCase) ||
                    col.DataPropertyName.Equals("MaSV", StringComparison.OrdinalIgnoreCase))
                {
                    return row.Cells[col.Index]?.Value?.ToString()?.Trim() ?? "";
                }
            }

            return row.Cells.Count > 0 ? row.Cells[0]?.Value?.ToString()?.Trim() ?? "" : "";
        }

        private void LoadDanhSach(IEnumerable<SinhVien> nguon = null)
        {
            var ds = (nguon ?? danhSachSV).ToList();

            var viewList = ds.Select(sv => new SinhVienView
            {
                MaSV = sv.MaSV,
                HoTen = sv.HoTen,
                NgaySinh = sv.NgaySinh.ToString("dd/MM/yyyy"),
                GioiTinh = sv.GioiTinh,
                Khoa = sv.Khoa,
                DiemTB = sv.DiemTB.HasValue
                    ? sv.DiemTB.Value.ToString("0.##", CultureInfo.InvariantCulture)
                    : "Chưa có"
            }).ToList();

            dgvKetQua.DataSource = null;
            dgvKetQua.DataSource = viewList;

            var thongKeKhoa = danhSachSV
                .GroupBy(sv => sv.Khoa)
                .Select(g => $"{g.Key}: {g.Count()}");

            lblTongSo.Text = $"Tổng số sinh viên: {ds.Count}   |   Theo Khoa: {string.Join(" - ", thongKeKhoa)}";
        }

        private bool KiemTraVaLayDuLieu(out string maSV, out string hoTen, out DateTime ngaySinh,
            out string gioiTinh, out string khoa, out double? diemTB, bool kiemTraTrungMa)
        {
            maSV = txtMaSV.Text.Trim();
            hoTen = txtHoVaTen.Text.Trim();
            ngaySinh = dateTimePicker1.Value.Date;
            gioiTinh = rdoNam.Checked ? "Nam" : "Nữ";
            khoa = cboKhoa.SelectedItem?.ToString() ?? cboKhoa.Text.Trim();
            diemTB = null;

            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Mã SV không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(hoTen))
            {
                MessageBox.Show("Họ và tên không được để trống!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoVaTen.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(khoa))
            {
                MessageBox.Show("Vui lòng chọn Khoa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboKhoa.Focus();
                return false;
            }

            string maCanKiemTra = maSV;
            if (kiemTraTrungMa && danhSachSV.Any(x => x.MaSV.Equals(maCanKiemTra, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Mã SV không được trùng với sinh viên đã có!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                txtMaSV.SelectAll();
                return false;
            }

            string diemText = txtDiemTB.Text.Trim();
            if (!string.IsNullOrEmpty(diemText) && !diemText.Equals("Chưa có", StringComparison.OrdinalIgnoreCase))
            {
                bool ok = double.TryParse(diemText, NumberStyles.Any, CultureInfo.CurrentCulture, out double d)
                       || double.TryParse(diemText.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out d);

                if (!ok || d < 0 || d > 10)
                {
                    MessageBox.Show("Điểm TB phải từ 0 đến 10 (hoặc để trống nếu chưa có)!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtDiemTB.Focus();
                    txtDiemTB.SelectAll();
                    return false;
                }
                diemTB = Math.Round(d, 2);
            }

            return true;
        }

        private void LamMoiNhapLieu()
        {
            dangSua = false;
            maSVDangSua = "";
            txtMaSV.ReadOnly = false;
            txtMaSV.Clear();
            txtHoVaTen.Clear();
            txtDiemTB.Clear();
            dateTimePicker1.Value = new DateTime(2000, 1, 1);
            rdoNam.Checked = true;
            if (cboKhoa.Items.Count > 0)
                cboKhoa.SelectedIndex = 0;
            txtMaSV.Focus();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            KhoiTaoUngDung();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            KhoiTaoUngDung();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (dangSua)
            {
                MessageBox.Show("Đang ở chế độ sửa sinh viên. Bấm 'Làm mới' để thêm mới!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!KiemTraVaLayDuLieu(out string maSV, out string hoTen, out DateTime ngaySinh,
                out string gioiTinh, out string khoa, out double? diemTB, kiemTraTrungMa: true))
                return;

            danhSachSV.Add(new SinhVien
            {
                MaSV = maSV,
                HoTen = hoTen,
                NgaySinh = ngaySinh,
                GioiTinh = gioiTinh,
                Khoa = khoa,
                DiemTB = diemTB
            });

            txtTimKiem.Clear();
            LoadDanhSach();
            LamMoiNhapLieu();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            if (!dangSua || string.IsNullOrEmpty(maSVDangSua))
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var svCanSua = danhSachSV.FirstOrDefault(x => x.MaSV.Equals(maSVDangSua, StringComparison.OrdinalIgnoreCase));
            if (svCanSua == null)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtMaSV.Text = svCanSua.MaSV;

            if (!KiemTraVaLayDuLieu(out _, out string hoTen, out DateTime ngaySinh,
                out string gioiTinh, out string khoa, out double? diemTB, kiemTraTrungMa: false))
                return;

            svCanSua.HoTen = hoTen;
            svCanSua.NgaySinh = ngaySinh;
            svCanSua.GioiTinh = gioiTinh;
            svCanSua.Khoa = khoa;
            svCanSua.DiemTB = diemTB;

            LoadDanhSach();
            LamMoiNhapLieu();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKetQua.CurrentRow == null || dgvKetQua.CurrentRow.Index < 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa trên bảng!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ma = LayMaSVTuDong(dgvKetQua.CurrentRow);
            var svChon = danhSachSV.FirstOrDefault(x => x.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (svChon == null) return;

            var kq = MessageBox.Show(
                $"Bạn có chắc chắn muốn xóa sinh viên \"{svChon.HoTen}\" ({svChon.MaSV}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (kq == DialogResult.Yes)
            {
                danhSachSV.Remove(svChon);
                LoadDanhSach();
                LamMoiNhapLieu();
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTimKiem.Clear();
            LamMoiNhapLieu();
            LoadDanhSach();
        }

        private void dgvKetQua_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvKetQua.Rows.Count)
                return;

            string ma = LayMaSVTuDong(dgvKetQua.Rows[e.RowIndex]);
            var sv = danhSachSV.FirstOrDefault(x => x.MaSV.Equals(ma, StringComparison.OrdinalIgnoreCase));
            if (sv == null) return;

            dangSua = true;
            maSVDangSua = sv.MaSV;
            txtMaSV.Text = sv.MaSV;
            txtMaSV.ReadOnly = true;
            txtHoVaTen.Text = sv.HoTen;
            dateTimePicker1.Value = sv.NgaySinh;

            if (sv.GioiTinh == "Nữ")
                rdoNu.Checked = true;
            else
                rdoNam.Checked = true;

            if (cboKhoa.Items.Contains(sv.Khoa))
                cboKhoa.SelectedItem = sv.Khoa;
            else
                cboKhoa.Text = sv.Khoa;

            txtDiemTB.Text = sv.DiemTB.HasValue
                ? sv.DiemTB.Value.ToString("0.##", CultureInfo.InvariantCulture)
                : "";
        }

        private void dgvKetQua_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dgvKetQua_CellClick(sender, e);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            string kw = txtTimKiem.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(kw))
            {
                LoadDanhSach();
                return;
            }

            var loc = danhSachSV.Where(sv =>
                (sv.MaSV ?? "").ToLower().Contains(kw) ||
                (sv.HoTen ?? "").ToLower().Contains(kw) ||
                (sv.Khoa ?? "").ToLower().Contains(kw));

            LoadDanhSach(loc);
        }

        // Giữ các hàm sự kiện cũ để Form1.Designer.cs luôn hợp lệ
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void radioButton2_CheckedChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void groupBox1_Enter(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { txtTimKiem_TextChanged(sender, e); }
        private void groupBox1_Enter_1(object sender, EventArgs e) { }
        private void lbKhoa_Click(object sender, EventArgs e) { }
        private void txtDiemTB_Click(object sender, EventArgs e) { }
        private void rdoNam_Click(object sender, EventArgs e) { }
        private void rdoNu_Click(object sender, EventArgs e) { }
        private void txtMaSV_Click(object sender, EventArgs e) { }
        private void txtHoVaTen_Click(object sender, EventArgs e) { }
        private void txtTimKiem_Click(object sender, EventArgs e) { }
        private void timkiem_Click(object sender, EventArgs e) { }
        private void khoa_Click(object sender, EventArgs e) { }
        private void DiemTB_Click(object sender, EventArgs e) { }
        private void GioiTinh_Click(object sender, EventArgs e) { }
        private void NgaySinh_Click(object sender, EventArgs e) { }
        private void HoVATen_Click(object sender, EventArgs e) { }
        private void MASV_Click(object sender, EventArgs e) { }
    }
}