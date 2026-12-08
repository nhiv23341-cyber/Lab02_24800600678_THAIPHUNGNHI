using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace BAI03
{
    public partial class Form1 : Form
    {
        private const string TRANG_THAI_TRONG = "Trong";
        private const string TRANG_THAI_DANG_CHON = "DangChon";
        private const string TRANG_THAI_DA_BAN = "DaBan";

        private const int GIA_VE = 80000;
        private const int TOI_DA_GHE = 8;

        private readonly List<string> gheDangChon = new List<string>();
        private readonly List<Button> danhSachButtonGhe = new List<Button>();
        private bool dangKhoiTaoPhim = false;

        public Form1()
        {
            InitializeComponent();

            button33.Click += button33_Click;
            button42.Click += button42_Click;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;

            TaoSoDoGhe();
            NapDanhSachPhim();
            CapNhatThongTinRealTime();
        }

        private void TaoSoDoGhe()
        {
            groupBox1.Controls.Clear();
            danhSachButtonGhe.Clear();

            char[] hangGhe = { 'A', 'B', 'C', 'D', 'E' };
            int soCot = 8;

            for (int r = 0; r < hangGhe.Length; r++)
            {
                for (int c = 1; c <= soCot; c++)
                {
                    string tenGhe = $"{hangGhe[r]}{c}";

                    Button btn = new Button
                    {
                        Name = "btn" + tenGhe,
                        Text = tenGhe,
                        Size = new Size(46, 38),
                        Margin = new Padding(3),
                        BackColor = Color.White,
                        ForeColor = Color.Black,
                        FlatStyle = FlatStyle.Flat,
                        Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                        Tag = TRANG_THAI_TRONG,
                        Cursor = Cursors.Hand
                    };

                    btn.FlatAppearance.BorderColor = Color.Silver;
                    btn.Click += BtnGhe_Click;

                    groupBox1.Controls.Add(btn);
                    danhSachButtonGhe.Add(btn);
                }
            }
        }

        private void NapDanhSachPhim()
        {
            dangKhoiTaoPhim = true;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(new object[]
            {
                "Avatar: Dòng Chảy Của Cát",
                "Người Nhện: Đa Vũ Trụ",
                "Elio",
                "Lật Mặt 8"
            });

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }
            dangKhoiTaoPhim = false;
        }

        private void BtnGhe_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;

            string trangThai = btn.Tag?.ToString() ?? TRANG_THAI_TRONG;
            string tenGhe = btn.Text;

            if (trangThai == TRANG_THAI_DA_BAN)
            {
                MessageBox.Show("Ghế đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (trangThai == TRANG_THAI_TRONG)
            {
                if (gheDangChon.Count >= TOI_DA_GHE)
                {
                    MessageBox.Show(
                        $"Mỗi lượt đặt tối đa {TOI_DA_GHE} ghế!",
                        "Vượt giới hạn",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                btn.Tag = TRANG_THAI_DANG_CHON;
                btn.BackColor = Color.Yellow;
                btn.ForeColor = Color.Black;
                gheDangChon.Add(tenGhe);
            }
            else if (trangThai == TRANG_THAI_DANG_CHON)
            {
                btn.Tag = TRANG_THAI_TRONG;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
                gheDangChon.Remove(tenGhe);
            }

            CapNhatThongTinRealTime();
        }

        private void CapNhatThongTinRealTime()
        {
            label3.Text = gheDangChon.Count == 0
                ? "(chưa chọn ghế nào)"
                : string.Join(", ", gheDangChon);

            int tongTien = gheDangChon.Count * GIA_VE;
            textBox2.Text = $"{tongTien:N0}đ";
        }

        private void button33_Click(object? sender, EventArgs e)
        {
            if (gheDangChon.Count == 0)
            {
                MessageBox.Show(
                    "Vui lòng chọn ít nhất 1 ghế!",
                    "Cảnh báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            int soLuong = gheDangChon.Count;
            string danhSachGhe = string.Join(", ", gheDangChon);
            int tongTien = soLuong * GIA_VE;

            DialogResult result = MessageBox.Show(
                $"Xác nhận đặt {soLuong} ghế: {danhSachGhe}, tổng {tongTien:N0}đ?",
                "Xác nhận đặt vé",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                foreach (Button btn in danhSachButtonGhe)
                {
                    if (btn.Tag?.ToString() == TRANG_THAI_DANG_CHON)
                    {
                        btn.Tag = TRANG_THAI_DA_BAN;
                        btn.BackColor = Color.Red;
                        btn.ForeColor = Color.White;
                    }
                }

                gheDangChon.Clear();
                CapNhatThongTinRealTime();

                MessageBox.Show(
                    "Đặt vé thành công! Chúc bạn xem phim vui vẻ.",
                    "Thành công",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void button42_Click(object? sender, EventArgs e)
        {
            if (gheDangChon.Count == 0) return;

            foreach (Button btn in danhSachButtonGhe)
            {
                if (btn.Tag?.ToString() == TRANG_THAI_DANG_CHON)
                {
                    btn.Tag = TRANG_THAI_TRONG;
                    btn.BackColor = Color.White;
                    btn.ForeColor = Color.Black;
                }
            }

            gheDangChon.Clear();
            CapNhatThongTinRealTime();
        }

        private void comboBox1_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (dangKhoiTaoPhim) return;

            if (gheDangChon.Count > 0)
            {
                DialogResult confirm = MessageBox.Show(
                    "Bạn đang có ghế được chọn dở dang. Đổi phim sẽ làm mất lựa chọn hiện tại, bạn có chắc muốn tiếp tục?",
                    "Xác nhận đổi phim",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (confirm != DialogResult.Yes)
                {
                    return;
                }
            }

            ResetToanBoSoDo();
        }

        private void ResetToanBoSoDo()
        {
            gheDangChon.Clear();

            foreach (Button btn in danhSachButtonGhe)
            {
                btn.Tag = TRANG_THAI_TRONG;
                btn.BackColor = Color.White;
                btn.ForeColor = Color.Black;
            }

            CapNhatThongTinRealTime();
        }

        private void groupBox1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}