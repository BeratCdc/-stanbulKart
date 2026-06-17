using AutoMapper;
using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using BusinessLayer.ValidationRules;
using EntitiyLayer.Entities;
using FluentValidation;
using Humanizer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Caching.Memory;
using PresentationLayer.Models;
using ClosedXML.Excel;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class UserTransactionController : Controller
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        private readonly IRoleService _roleService;
        private readonly ICardService _cardService;
        private readonly IMemoryCache _memoryCache;
        public UserTransactionController(IUserService userService, IMapper mapper, IRoleService roleService, ICardService cardService, IMemoryCache memoryCache)
        {
            _userService = userService;
            _mapper = mapper;
            _roleService = roleService;
            _cardService = cardService;
            _memoryCache = memoryCache;
        }

        public IActionResult Index()
        {           
            return View();
        }
        [HttpPost]
        public IActionResult GetUsersData()
        {
            var draw = Request.Form["draw"].FirstOrDefault();
            var start = Request.Form["start"].FirstOrDefault();
            var length = Request.Form["length"].FirstOrDefault();
            var searchValue = Request.Form["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            var result = _userService.TGetUsersServerSide(searchValue, skip, pageSize);

            return Json(new
            {
                draw,
                recordsTotal = result.TotalCount,
                recordsFiltered = result.FilteredCount,
                data = result.Data
            });
        }
        public IActionResult Create()
        {
            var roles = _roleService.GetRoles();

            ViewBag.Roles = roles.Select(x => new SelectListItem
            {
                Text = x.RoleName,
                Value = x.Id.ToString(),
                Selected = x.Id == 2 
            }).ToList();
            return View();
        }
        [HttpPost]
        public IActionResult ChangeStatus(int id)
        {
            var user = _userService.TGetByID(id);
            if (user == null) return NotFound();
            user.IsActive = !user.IsActive;
            _userService.TUpdate(user);
            _memoryCache.Remove("DashboardStats");
            return RedirectToAction("Index", new { area = "Admin" });
        }
        [HttpPost]
        public IActionResult Create(UserAddDto dto)
        {
            var validator = new UserAddValidator();
            var validationResult = validator.Validate(dto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                var roles = _roleService.GetRoles();
                ViewBag.Roles = roles.Select(x => new SelectListItem { Text = x.RoleName, Value = x.Id.ToString() }).ToList();
                return View(dto);
            }
            var user = _mapper.Map<User>(dto);
            user.RoleId = dto.RoleId > 0 ? dto.RoleId : 2;
            _userService.TAdd(user);
            _memoryCache.Remove("DashboardStats");
            return RedirectToAction("Index", new { area = "Admin" });
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var user = _userService.TGetByID(id);
            if (user == null) return NotFound();
            user.IsActive = false;
            _userService.TDelete(user);

            _memoryCache.Remove("DashboardStats");

            return RedirectToAction("Index", new { area = "Admin" });
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var userıd = _userService.TGetByID(id);
            if (userıd == null) return NotFound();
            var roles = _roleService.GetRoles();
            List<CardListDto> userCards = new List<CardListDto>();
            if (userıd.RoleId != 1)
            {
                var rawCards = _cardService.TGetCardsByUserId(id);
                userCards = _mapper.Map<List<CardListDto>>(rawCards);
            }
            var viewmodel = new UserUpdateViewModel
            {
                UpdateDto = _mapper.Map<UserUpdateDto>(userıd),
                UserCards = _mapper.Map<List<CardListDto>>(userCards),
                RoleList = roles.Select(x => new SelectListItem
                {
                    Text = x.RoleName,
                    Value = x.Id.ToString(),
                    Selected = x.Id == userıd.RoleId
                }).ToList()
            };

            return View(viewmodel);
        }
        [HttpPost]
        public IActionResult Update(UserUpdateViewModel viewModel)
        {
            if (viewModel.UpdateDto.RoleId == 0)
            {
                return Content("BİNGO! HATA BURADA: Sen ekrandan rol seçtin ama Controller'a RoleId SIFIR (0) olarak geldi! DTO'yu veya HTML'deki asp-for etiketini kontrol etmeliyiz.");
            }
            var validator = new UserUpdateValidator();
            var validationResult = validator.Validate(viewModel.UpdateDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                var roles = _roleService.GetRoles();
                viewModel.RoleList = roles.Select(x => new SelectListItem
                {
                    Text = x.RoleName,
                    Value = x.Id.ToString(),
                    Selected = x.Id == viewModel.UpdateDto.RoleId
                }).ToList();

                // Kartları da tekrar çekiyoruz
                if (viewModel.UpdateDto.RoleId != 1)
                {
                    var rawCards = _cardService.TGetCardsByUserId(viewModel.UpdateDto.Id);
                    viewModel.UserCards = _mapper.Map<List<CardListDto>>(rawCards);
                }
                else
                {
                    viewModel.UserCards = new List<CardListDto>(); // NullReference hatası almamak için boş liste
                }
                return View(viewModel);
            }
            var userupdate = _userService.TGetByID(viewModel.UpdateDto.Id);
            userupdate.FirstName = viewModel.UpdateDto.FirstName;
            userupdate.LastName = viewModel.UpdateDto.LastName;
            userupdate.IdentityNumber = viewModel.UpdateDto.IdentityNumber;
            userupdate.Email = viewModel.UpdateDto.Email;

            if (!string.IsNullOrWhiteSpace(viewModel.UpdateDto.Password))
            {
                userupdate.Password = BCrypt.Net.BCrypt.HashPassword(viewModel.UpdateDto.Password);
            }
            if (viewModel.UpdateDto.RoleId > 0)
            {
                userupdate.RoleId = viewModel.UpdateDto.RoleId;
            }

            _userService.TUpdate(userupdate);
            return RedirectToAction("Index", new { area = "Admin" });
        }
        public IActionResult ExportToExcel()
        {
            // 1. Veritabanından güncel kullanıcı listesini çekiyoruz
            var users = _userService.TGetActiveUsers();

            // 2. Yeni bir Excel Çalışma Kitabı (Workbook) oluşturuyoruz
            using (var workbook = new XLWorkbook())
            {
                // 3. Bir sayfa ekliyoruz ve adını veriyoruz
                var worksheet = workbook.Worksheets.Add("Kullanıcı Listesi");

                // 4. Başlık satırlarını (Header) oluşturuyoruz
                worksheet.Cell(1, 1).Value = "ID";
                worksheet.Cell(1, 2).Value = "Ad";
                worksheet.Cell(1, 3).Value = "Soyad";
                worksheet.Cell(1, 4).Value = "E-Posta";
                worksheet.Cell(1, 5).Value = "Rol";
                worksheet.Cell(1, 6).Value = "Durum";

                // Başlıkları biraz süsleyelim (Burası opsiyonel ama kurumsal görünür)
                var headerRange = worksheet.Range("A1:F1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;

                // 5. Verileri satır satır döngüyle Excel'e yazıyoruz
                int rowCount = 2; // Veriler 2. satırdan başlayacak
                foreach (var user in users)
                {
                    worksheet.Cell(rowCount, 1).Value = user.Id;
                    worksheet.Cell(rowCount, 2).Value = user.FirstName;
                    worksheet.Cell(rowCount, 3).Value = user.LastName;
                    worksheet.Cell(rowCount, 4).Value = user.Email;
                    worksheet.Cell(rowCount, 5).Value = user.RoleId == 1 ? "Admin" : "Kullanıcı";
                    worksheet.Cell(rowCount, 6).Value = user.IsActive ? "Aktif" : "Pasif";
                    rowCount++;
                }

                // Sütun genişliklerini içeriğe göre otomatik ayarla
                worksheet.Columns().AdjustToContents();

                // 6. Dosyayı bir MemoryStream (Hafıza Akışı) içine kaydediyoruz
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    var content = stream.ToArray();

                    // 7. Tarayıcıya "Sana bir Excel dosyası gönderiyorum, bunu indir" diyoruz
                    return File(
                        content,
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        "Kullanici_Listesi_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx"
                    );
                }
            }
        }
    }
}
