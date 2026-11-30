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

## 🔑 Hazır Test Hesapları (Seed Data)

Proje ilk çalıştırıldığında veritabanı ve örnek veriler otomatik olarak oluşturulur:

| Rol | Kullanıcı Adı | Şifre | Yetki Kapsamı |
|---|---|---|---|
| **Yönetici (Admin)** | `admin` | `admin` | Tüm yönetim paneli, kullanıcı yönetimi, ödevler, dersler, teslimler |
| **Öğretmen** | `ogretmen` | `123` | Ödev oluşturma, dersler, öğrenci teslimlerini notlandırma |
| **Öğrenci** | `ogrenci` | `123` | Ödevleri ve dersleri görüntüleme |

*(Giriş ekranında bulunan hızlı test butonları ile şifre yazmadan tek tıkla form doldurulabilir).*

---

## 🚀 Projeyi Çalıştırma Adımları

1. **Projeyi Açın:** `ReyhanOdevDagitimPortali.sln` çözüm dosyasını Visual Studio 2022 ile açın.
2. **Veritabanını Kontrol Edin:** `appsettings.json` dosyasında SQL Server bağlantısı varsayılan olarak `(localdb)\mssqllocaldb` olarak ayarlanmıştır:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ReyhanOdevDagitimDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   }
   ```
   *(Eğer okul laboratuvarındaki SQL Server Express'i kullanacaksanız `Server=.\\SQLEXPRESS;...` veya `Server=.;...` yapabilirsiniz).*
3. **Migration (İsteğe Bağlı):** Proje çalıştığında `DbInitializer.Initialize` metodu veritabanını ve örnek verileri otomatik oluşturur. Dilerseniz `Package Manager Console` üzerinden şu komutları da verebilirsiniz:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```
4. **Çalıştırın:** `F5` tuşuna basarak projeyi başlatın. Otomatik olarak `/Account/Login` sayfasına yönlendirileceksiniz.

---

## 🌐 GitHub'a Yükleme Rehberi

Terminal veya Git Bash açarak proje klasöründe şu komutları çalıştırabilirsiniz:

```bash
cd ReyhanOdevDagitimPortali
git init
git add .
git commit -m "Reyhan - İnternet Programcılığı I Vize Projesi (Ödev Dağıtım Portalı)"
git branch -M main
git remote add origin https://github.com/KULLANICI_ADINIZ/ReyhanOdevDagitimPortali.git
git push -u origin main
```
