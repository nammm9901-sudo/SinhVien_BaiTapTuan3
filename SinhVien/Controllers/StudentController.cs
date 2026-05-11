using Microsoft.AspNetCore.Mvc;
using SinhVien.Models;

namespace SinhVien.Controllers
{
    public class StudentController : Controller
    {
        // Lưu tạm số lượng SV đăng ký theo từng chuyên ngành (in-memory, demo)
        private static Dictionary<string, int> _soLuongTheoNganh = new Dictionary<string, int>
        {
            { "CNPM", 0 },
            { "HTTT", 0 },
            { "ANM",  0 },
            { "TTNT", 0 },
            { "MMT",  0 },
        };

        // GET: /Student/Index
        public IActionResult Index()
        {
            return View();
        }

        // POST: /Student/Index — nhận form, chuyển sang ShowKQ
        [HttpPost]
        public IActionResult Index(StudentModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Tăng số lượng SV đã đăng ký ngành này
            if (_soLuongTheoNganh.ContainsKey(model.ChuyenNganh))
                _soLuongTheoNganh[model.ChuyenNganh]++;
            else
                _soLuongTheoNganh[model.ChuyenNganh] = 1;

            // Truyền dữ liệu sang ShowKQ qua TempData
            TempData["MSSV"] = model.MSSV;
            TempData["HoTen"] = model.HoTen;
            TempData["DiemTB"] = model.DiemTB.ToString();
            TempData["ChuyenNganh"] = model.ChuyenNganh;
            TempData["SoLuong"] = _soLuongTheoNganh[model.ChuyenNganh];

            return RedirectToAction("ShowKQ");
        }

        // GET: /Student/ShowKQ
        public IActionResult ShowKQ()
        {
            // Nếu không có dữ liệu (truy cập thẳng URL) → quay lại form
            if (TempData["MSSV"] == null)
                return RedirectToAction("Index");

            ViewBag.MSSV = TempData["MSSV"];
            ViewBag.HoTen = TempData["HoTen"];
            ViewBag.DiemTB = TempData["DiemTB"];
            ViewBag.ChuyenNganh = TempData["ChuyenNganh"];
            ViewBag.SoLuong = TempData["SoLuong"];

            return View();
        }
    }
}
