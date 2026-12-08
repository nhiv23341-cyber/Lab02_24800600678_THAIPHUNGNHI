using System;
using System.Globalization;
using System.Windows.Forms;

namespace BAI01
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool LayHaiSo(out double a, out double b)
        {
            a = 0;
            b = 0;

            bool ok1 = double.TryParse(txtSo1.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out a)
                      || double.TryParse(txtSo1.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out a);

            bool ok2 = double.TryParse(txtSo2.Text.Trim(), NumberStyles.Any, CultureInfo.CurrentCulture, out b)
                      || double.TryParse(txtSo2.Text.Trim().Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out b);

            if (!ok1 || !ok2)
            {
                MessageBox.Show("Vui lòng nhập số hợp lệ ở cả 2 ô!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void HienThiKetQua(string phepToan, double a, double b, double ketQua)
        {
            label5.Text = ketQua.ToString();
            lstLichSu.Items.Add($"{a} {phepToan} {b} = {ketQua}");
        }

        private void btnCong_nenha(object sender, EventArgs e)
        {
            if (LayHaiSo(out double a, out double b))
            {
                HienThiKetQua("+", a, b, a + b);
            }
        }

        private void btnTru_ne(object sender, EventArgs e)
        {
            if (LayHaiSo(out double a, out double b))
            {
                HienThiKetQua("-", a, b, a - b);
            }
        }

        private void btnNhan_ne(object sender, EventArgs e)
        {
            if (LayHaiSo(out double a, out double b))
            {
                HienThiKetQua("x", a, b, a * b);
            }
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            if (LayHaiSo(out double a, out double b))
            {
                if (b == 0)
                {
                    MessageBox.Show("Không thể chia cho 0!", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                HienThiKetQua("/", a, b, a / b);
            }
        }

        private void btnXoaLichSu_Click(object sender, EventArgs e)
        {
            lstLichSu.Items.Clear();
            label5.Text = "";
        }

        private void lstLichSu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstLichSu.SelectedItem != null)
            {
                label5.Text = lstLichSu.SelectedItem.ToString();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {
        }

        private void label5_Click_1(object sender, EventArgs e)
        {
        }
    }
}