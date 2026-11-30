using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ReyhanOdevDagitimPortali.ViewModels
{
    public class AssignmentViewModel
    {
        public int AssignmentId { get; set; }

        [Required(ErrorMessage = "Ödev başlığı zorunludur.")]
        [StringLength(200, ErrorMessage = "Başlık en fazla 200 karakter olabilir.")]
        [Display(Name = "Ödev Başlığı")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ödev açıklaması zorunludur.")]
        [Display(Name = "Açıklama")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Lütfen bir ders seçiniz.")]
        [Display(Name = "Ders")]
        public int CourseId { get; set; }

        public string? CourseName { get; set; }

        [Required(ErrorMessage = "Son teslim tarihi zorunludur.")]
        [Display(Name = "Son Teslim Tarihi")]
        [DataType(DataType.DateTime)]
        public DateTime Deadline { get; set; } = DateTime.Now.AddDays(7);

        public DateTime CreatedDate { get; set; } = DateTime.Now;

        public int TeacherId { get; set; }
        public string? TeacherName { get; set; }

        [Display(Name = "Ödev Ek Dosyası (PDF, Zip vb.)")]
        public IFormFile? AttachmentFile { get; set; }

        public string? ExistingAttachmentPath { get; set; }
        public int SubmissionCount { get; set; }
    }
}
