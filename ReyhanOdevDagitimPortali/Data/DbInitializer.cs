using Microsoft.EntityFrameworkCore;
using ReyhanOdevDagitimPortali.Models;

namespace ReyhanOdevDagitimPortali.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Veritabanı yoksa oluşturulmasını sağla
            context.Database.EnsureCreated();

            // Eğer kullanıcı tablosu doluysa işlem yapma
            if (context.Users.Any())
            {
                return;
            }

            // 1. Örnek Kullanıcılar
            var admin = new User
            {
                FullName = "Reyhan Yönetici",
                UserName = "admin",
                Email = "admin@reyhanodev.edu.tr",
                Password = "admin", // Kolay test için
                Role = UserRole.Admin,
                CreatedAt = DateTime.Now
            };

            var teacher1 = new User
            {
                FullName = "Ahmet Yılmaz (Öğretim Görevlisi)",
                UserName = "ogretmen",
                Email = "ahmet@reyhanodev.edu.tr",
                Password = "123",
                Role = UserRole.Ogretmen,
                CreatedAt = DateTime.Now
            };

            var student1 = new User
            {
                FullName = "Reyhan Öğrenci",
                UserName = "ogrenci",
                Email = "ogrenci@reyhanodev.edu.tr",
                Password = "123",
                Role = UserRole.Ogrenci,
                CreatedAt = DateTime.Now
            };

            var student2 = new User
            {
                FullName = "Mehmet Demir",
                UserName = "mehmet",
                Email = "mehmet@reyhanodev.edu.tr",
                Password = "123",
                Role = UserRole.Ogrenci,
                CreatedAt = DateTime.Now
            };

            context.Users.AddRange(admin, teacher1, student1, student2);
            context.SaveChanges();

            // 2. Örnek Dersler
            var course1 = new Course
            {
                CourseName = "İnternet Programcılığı I",
                CourseCode = "IP101",
                TeacherId = teacher1.UserId
            };

            var course2 = new Course
            {
                CourseName = "Veritabanı Yönetim Sistemleri",
                CourseCode = "VT201",
                TeacherId = teacher1.UserId
            };

            context.Courses.AddRange(course1, course2);
            context.SaveChanges();

            // 3. Örnek Ödevler
            var assignment1 = new Assignment
            {
                Title = "ASP.NET Core MVC ile Ödev Dağıtım Portalı",
                Description = "Yönergede belirtilen iş paketlerine uygun olarak Repository Pattern ve Code-First kullanılarak yönetim paneli ve ödev takip sistemi kodlanacaktır.",
                CreatedDate = DateTime.Now.AddDays(-3),
                Deadline = DateTime.Now.AddDays(14),
                CourseId = course1.CourseId,
                TeacherId = teacher1.UserId
            };

            var assignment2 = new Assignment
            {
                Title = "SQL Server Code-First ve Migration Raporu",
                Description = "İlişkisel veritabanı şeması ve Migration adımlarının ekran görüntüleriyle birlikte teslim edilmesi.",
                CreatedDate = DateTime.Now.AddDays(-1),
                Deadline = DateTime.Now.AddDays(7),
                CourseId = course2.CourseId,
                TeacherId = teacher1.UserId
            };

            context.Assignments.AddRange(assignment1, assignment2);
            context.SaveChanges();

            // 4. Örnek Ödev Teslimi
            var submission1 = new Submission
            {
                AssignmentId = assignment1.AssignmentId,
                StudentId = student1.UserId,
                SubmissionDate = DateTime.Now,
                FileName = "proje_raporu.pdf",
                FilePath = "/uploads/ornek_rapor.pdf",
                StudentNote = "Hocam projemi tamamladım, ekte proje raporu bulunmaktadır.",
                Grade = 95,
                TeacherFeedback = "Çok başarılı ve mimariye uygun bir çalışma olmuş, tebrikler."
            };

            context.Submissions.Add(submission1);
            context.SaveChanges();
        }
    }
}
