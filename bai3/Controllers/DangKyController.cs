using bai3.Models;
using Microsoft.AspNetCore.Mvc;

namespace bai3.Controllers
{
    public class DangKyController : Controller
    {
        private static List<SinhVienModel> danhSachSV =
            new List<SinhVienModel>();

        // GET
        public IActionResult FormDangKy()
        {
            return View();
        }

        // POST
        [HttpPost]
        public IActionResult KetQuaDangKy(SinhVienModel sv)
        {
            danhSachSV.Add(sv);

            int soLuong = danhSachSV.Count(
                x => x.NganhHoc == sv.NganhHoc
            );

            ViewBag.SoLuong = soLuong;

            return View(sv);
        }
    }
}