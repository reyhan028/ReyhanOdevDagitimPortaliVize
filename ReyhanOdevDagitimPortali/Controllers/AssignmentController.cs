using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ReyhanOdevDagitimPortali.Models;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;
using System.Security.Claims;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class AssignmentController : Controller
    {
        private readonly IAssignmentRepository _assignmentRepository;
        private readonly ICourseRepository _courseRepository;
        private readonly IUserRepository _userRepository;
        private readonly IWebHostEnvironment _env;

        public AssignmentController(
            IAssignmentRepository assignmentRepository,
            ICourseRepository courseRepository,
            IUserRepository userRepository,
            IWebHostEnvironment env)
        {
            _assignmentRepository = assignmentRepository;
            _courseRepository = courseRepository;
            _userRepository = userRepository;
            _env = env;
        }

        // Ödev Listesi
        public async Task<IActionResult> Index()
        {
            var assignments = await _assignmentRepository.GetAssignmentsWithDetailsAsync();
            return View(assignments);
        }

        // Yeni Ödev Ekle (GET)
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropdownsAsync();
            return View(new AssignmentViewModel { Deadline = DateTime.Now.AddDays(7) });
        }

        // Yeni Ödev Ekle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AssignmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model.CourseId);
                return View(model);
            }

            // Giriş yapmış kullanıcının ID'sini al
            var currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            string? attachmentPath = null;
            if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                if (!Directory.Exists(uploadsFolder))
                {
                    Directory.CreateDirectory(uploadsFolder);
                }

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.AttachmentFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.AttachmentFile.CopyToAsync(fileStream);
                }
                attachmentPath = "/uploads/" + uniqueFileName;
            }

            var assignment = new Assignment
            {
                Title = model.Title,
                Description = model.Description,
                CourseId = model.CourseId,
                TeacherId = currentUserId,
                Deadline = model.Deadline,
                CreatedDate = DateTime.Now,
                AttachmentPath = attachmentPath
            };

            await _assignmentRepository.AddAsync(assignment);
            TempData["SuccessMessage"] = "Ödev başarıyla oluşturuldu ve yayınlandı.";
            return RedirectToAction(nameof(Index));
        }

        // Ödev Düzenle (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var assignment = await _assignmentRepository.GetByIdAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }

            var model = new AssignmentViewModel
            {
                AssignmentId = assignment.AssignmentId,
                Title = assignment.Title,
                Description = assignment.Description,
                CourseId = assignment.CourseId,
                Deadline = assignment.Deadline,
                TeacherId = assignment.TeacherId,
                ExistingAttachmentPath = assignment.AttachmentPath
            };

            await PopulateDropdownsAsync(assignment.CourseId);
            return View(model);
        }

        // Ödev Düzenle (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AssignmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(model.CourseId);
                return View(model);
            }

            var assignment = await _assignmentRepository.GetByIdAsync(model.AssignmentId);
            if (assignment == null)
            {
                return NotFound();
            }

            assignment.Title = model.Title;
            assignment.Description = model.Description;
            assignment.CourseId = model.CourseId;
            assignment.Deadline = model.Deadline;

            if (model.AttachmentFile != null && model.AttachmentFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads");
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(model.AttachmentFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await model.AttachmentFile.CopyToAsync(fileStream);
                }
                assignment.AttachmentPath = "/uploads/" + uniqueFileName;
            }

            await _assignmentRepository.UpdateAsync(assignment);
            TempData["SuccessMessage"] = "Ödev başarıyla güncellendi.";
            return RedirectToAction(nameof(Index));
        }

        // Ödev Detayları
        public async Task<IActionResult> Details(int id)
        {
            var assignment = await _assignmentRepository.GetAssignmentWithDetailsAsync(id);
            if (assignment == null)
            {
                return NotFound();
            }
            return View(assignment);
        }

        // -------------------------------------------------------------
        // AJAX İLE ÖDEV SİLME METODU (Yönerge Madde 8 Şartı)
        // -------------------------------------------------------------
        [HttpPost]
        public async Task<IActionResult> DeleteAjax(int id)
        {
            try
            {
                var assignment = await _assignmentRepository.GetByIdAsync(id);
                if (assignment == null)
                {
                    return Json(new { success = false, message = "Silinmek istenen ödev bulunamadı." });
                }

                // Varsa ekli dosyasını sil
                if (!string.IsNullOrEmpty(assignment.AttachmentPath))
                {
                    var fullPath = Path.Combine(_env.WebRootPath, assignment.AttachmentPath.TrimStart('/'));
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }

                await _assignmentRepository.DeleteAsync(id);
                return Json(new { success = true, message = $"'{assignment.Title}' başlıklı ödev başarıyla silindi." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Silme işlemi sırasında hata oluştu: " + ex.Message });
            }
        }

        // Standart Silme Fallback
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _assignmentRepository.DeleteAsync(id);
            TempData["SuccessMessage"] = "Ödev silindi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDropdownsAsync(int? selectedCourseId = null)
        {
            var courses = await _courseRepository.GetAllAsync();
            ViewBag.Courses = new SelectList(courses, "CourseId", "CourseName", selectedCourseId);
        }
    }
}
