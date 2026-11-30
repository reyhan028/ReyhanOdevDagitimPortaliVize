# Ödev Dağıtım Portalı - İnternet Programcılığı I Vize Projesi

**Öğrenci Adı:** Reyhan  
**Bölüm:** Bilgisayar Programcılığı  
**Ders:** İnternet Programcılığı I  
**Ödev Konusu:** Ödev Dağıtım Portalı (Öğrenci No Son Rakamı: 8)  
**Platform / Altyapı:** Visual Studio 2022, .NET 7.0 Core MVC, SQL Server, Entity Framework Core (Code-First), Bootstrap 4+, AJAX  

---

## 📋 Vize (Ara Sınav) İş Paketleri Uygunluk Tablosu

| İş Paketi | Durum | Projedeki Karşılığı |
|---|:---:|---|
| **1. Veritabanının Tasarımı** | Tamamlandı | Code-First yaklaşımı ile `User`, `Course`, `Assignment`, `Submission` ilişkisel tabloları kuruldu. |
| **2. Model ve ViewModel'lerin Oluşturulması** | Tamamlandı | `Models/` ve `ViewModels/` altında güçlü DataAnnotations doğrulamalı modeller hazırlandı. |
| **3. Veritabanı Bağlantısı ve Migration İşlemleri** | Tamamlandı | `AppDbContext.cs` ve `appsettings.json` üzerinden SQL Server Code-First yapısı ve otomatik Seed Data oluşturuldu. |
| **4. Repository Yapısının Oluşturulması** | Tamamlandı | `IRepository<T>`, `GenericRepository<T>` ve her modele özel somut repository interface'leri ile tam Dependency Injection uygulandı. |
| **5. Yönetici (Admin) Panelin Tasarımı** | Tamamlandı | Bootstrap 4 tabanlı SB Admin 2 şablonu "Reyhan Ödev Dağıtım Portalı" kimliğiyle uyarlandı. |
| **6. Cookie Bazlı Oturum Açma ve Yetkilendirme** | Tamamlandı | `CookieAuthenticationDefaults` ile form oturumu, Claim bazlı yetkilendirme (`[Authorize(Roles = "Admin,Ogretmen")]`) sağlandı. |
| **7. Yönetici Sayfalarının Kodlanması** | Tamamlandı | Dashboard, Ödev Yönetimi (CRUD), Ders Yönetimi, Teslim Değerlendirme & Not Verme, Kullanıcı Yönetimi kodlandı. |
| **8. En Az Bir Bölümde AJAX Metodunun Kullanılması** | Tamamlandı | Ödevler listesinde SweetAlert2 destekli **sayfa yenilenmeden çalışan AJAX POST Silme (`deleteAssignmentAjax`)** uygulandı. |
| **9. Kodların GitHub Platformuna Yüklenmesi** | Hazır | Proje tertemiz, `.vs` ve `bin/obj` dosyalarından arındırılmış ve `.gitignore` ile GitHub'a yüklenmeye hazır hale getirildi. |

---
