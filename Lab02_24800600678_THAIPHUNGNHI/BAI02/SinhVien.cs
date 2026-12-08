using System;
using System.ComponentModel;

namespace BAI02
{
    public class SinhVien
    {
        [DisplayName("Mã SV")]
        public string MaSV { get; set; } = "";

        [DisplayName("Họ và Tên")]
        public string HoTen { get; set; } = "";

        [DisplayName("Ngày sinh")]
        public DateTime NgaySinh { get; set; }

        [DisplayName("Giới tính")]
        public string GioiTinh { get; set; } = "Nam";

        [DisplayName("Khoa")]
        public string Khoa { get; set; } = "";

        [DisplayName("Điểm TB")]
        public double? DiemTB { get; set; } // null = Chưa có
    }
}