using System.ComponentModel.DataAnnotations;

namespace SinhVien.Models
{
    public class StudentModel
    {
        [Required(ErrorMessage = "Vui lòng nhập MSSV")]
        [Display(Name = "Mã số sinh viên")]
        public string MSSV { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập họ tên")]
        [Display(Name = "Họ tên")]
        public string HoTen { get; set; } = "";

        [Required(ErrorMessage = "Vui lòng nhập điểm TB")]
        [Range(0, 10, ErrorMessage = "Điểm TB phải từ 0 đến 10")]
        [Display(Name = "Điểm trung bình")]
        public double DiemTB { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyên ngành")]
        [Display(Name = "Chuyên ngành")]
        public string ChuyenNganh { get; set; } = "";
    }
}
