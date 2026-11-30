using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ReyhanOdevDagitimPortali.Repositories;
using ReyhanOdevDagitimPortali.ViewModels;

namespace ReyhanOdevDagitimPortali.Controllers
{
    [Authorize(Roles = "Admin,Ogretmen")]
    public class SubmissionController : Controller
    {
        private readonly ISubmissionRepository _submissionRepository;
        private readonly IWebHostEnvironment _env;

        public SubmissionController(ISubmissionRepository submissionRepository, IWebHostEnvironment env)
        {
            _submissionRepository = submissionRepository;
            _env = env;
        }

        // Teslim Edilen Ödevler Listesi
        public async Task<IActionResult> Index(int? assignmentId = null)
        {
            if (assignmentId.HasValue)
            {
                var filtered = await _submissionRepository.GetSubmissionsByAssignmentAsync(assignmentId.Value);
                return View(filtered);
            }

            var submissions = await _submissionRepository.GetSubmissionsWithDetailsAsync();
            return View(submissions);
        }

        // Ödevi Değerlendir / Not Ver (GET)
        [HttpGet]
        public async Task<IActionResult> Review(int id)
        {
            var submission = await _submissionRepository.GetSubmissionWithDetailsAsync(id);
            if (submission == null)
            {
                return NotFound();
            }

            var model = new SubmissionReviewViewModel
            {
                SubmissionId = submission.SubmissionId,
                AssignmentId = submission.AssignmentId,
                AssignmentTitle = submission.Assignment?.Title ?? "",
                CourseName = submission.Assignment?.Course?.CourseName ?? "",
                StudentName = submission.Student?.FullName ?? "",
                SubmissionDate = submission.SubmissionDate,
                FilePath = submission.FilePath,
                FileName = submission.FileName,
                StudentNote = submission.StudentNote,
                Grade = submission.Grade,
                TeacherFeedback = submission.TeacherFeedback
            };

            return View(model);
        }

        // Ödevi Değerlendir / Not Ver (POST)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Review(SubmissionReviewViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var submission = await _submissionRepository.GetByIdAsync(model.SubmissionId);
            if (submission == null)
            {
                return NotFound();
            }

            submission.Grade = model.Grade;
            submission.TeacherFeedback = model.TeacherFeedback;

            await _submissionRepository.UpdateAsync(submission);
            TempData["SuccessMessage"] = "Ödev başarıyla notlandırıldı ve geri bildirim kaydedildi.";
            return RedirectToAction(nameof(Index));
        }

        // Teslim Edilen Dosyayı İndir
        public IActionResult Download(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                return BadRequest();
            }

            var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
            if (!System.IO.File.Exists(fullPath))
            {
                TempData["ErrorMessage"] = "İstenen dosya sunucuda bulunamadı.";
                return RedirectToAction(nameof(Index));
            }

            var fileName = Path.GetFileName(fullPath);
            var fileBytes = System.IO.File.ReadAllBytes(fullPath);
            return File(fileBytes, "application/octet-stream", fileName);
        }
    }
}
