# fabrika-otomasyon-projesi
**Kocaeli Üniversitesi - Bilişim Sistemleri Mühendisliği TBL331: Veritabanı Yönetim Sistemleri Dönem Projesi**

------------------------------------------

**1. Proje Özeti ve Genel Yapı :**

   - Geliştirilen proje, fabrikadaki tüm operasyonel süreçleri tek bir merkezden yönetmeyi sağlayan web tabanlı ve kapsamlı bir otomasyon sistemidir.
   - Sistem; makine verimliliğini, sıcaklık/basınç gibi sensör verilerini, çalışan vardiyalarını, üretim emirlerini ve oluşan alarmları anlık olarak takip edip kayıt altına alır.
   - Veritabanı yapısı, veri tekrarını ve anomaliyi önlemek amacıyla 5N (Beşinci Normal Form) kurallarına tam uygun olarak tasarlanmıştır.  
   - Proje gereksinimlerine uygun olarak arka planda veri loglama için Trigger'lar, veri gösterimi için View'lar ve karmaşık işlemler için Stored Procedure'ler aktif olarak kullanılmaktadır. 
   - Sistemin test edilebilmesi için her tabloya gerçeği yansıtan en az 10 adet ilişkisel test verisi (dummy data) entegre edilmiştir.

------------------------------------------

**2. Problem Tanımı :**

   - Günümüz üretim tesislerinde makinelerin anlık durumu, personel vardiyaları, sensör verileri ve üretim emirleri genelde birbirinden bağımsız, manuel veya parçalı sistemlerde takip edilmektedir.  
   - Bu dağınık yapı; veri tutarsızlıklarına, üretim gecikmelerine, makinelerin bakım zamanlarının kaçırılmasına ve olası arızalara (alarmlara) geç müdahale edilmesine yol açmaktadır.  
   - Proje, tüm bu verileri merkezi, ilişkisel ve güvenli bir veritabanında toplayarak yöneticilere anlık izlenebilirlik sunmayı hedeflemektedir.
  
------------------------------------------

**3. Yapılan Araştırmalar**

  - **İlişkisel Veri Silme (Foreign Key) Sorunu:** Bir makine veya çalışan silinmek istendiğinde SQL'in kısıtlamalara takılması araştırılmış; önce alt (child) tabloların, sonra ana (parent) tablonun silindiği özel "ExecuteSqlRaw" komutlarıyla güvenli silme yapısı kurulmuştur.
  - **ID Sayaçlarının Sıfırlanması:** Dummy data giriş-çıkışları sırasında kayan otomatik artan ID'leri (Identity) düzeltmek için araştırmalar yapılmış ve DBCC CHECKIDENT komutu ile tüm tabloları fabrika ayarlarına döndüren özel bir script geliştirilmiştir.
  - **C# ve SQL NULL Değer Uyuşmazlığı:** Veritabanında şifre kısıtlaması kaldırılıp alan "NULL" yapılınca C# tarafında alınan SqlNullValueException hatası araştırılmış, ilgili değişkenler model tarafında Nullable (string?) olarak güncellenerek çözülmüştür.
  - **UNIQUE Kısıtlamaları:** Sistemdeki esnekliği artırmak adına, "aynı isimde iki çalışan olamaz" gibi varsayılan benzersizlik kısıtlamalarının (UQ_...) dinamik olarak bulunup silinmesi için Cursor tabanlı SQL scriptleri araştırılıp projeye entegre edilmiştir.

------------------------------------------

**4. Akış Şeması :**

<img width="1600" height="1369" alt="WhatsApp Image 2026-06-05 at 11 37 36" src="https://github.com/user-attachments/assets/aedc0e51-7410-4b23-a9fd-5c290eb9b57c" />



------------------------------------------

**5. Yazılım Mimarisi ve Geliştirme Ortamı :**

  - **Geliştirme Ortamı (IDE):** Visual Studio 2026   
  -  **Programlama Dili ve Framework:** C# / ASP.NET Core MVC
  -  **Veritabanı Yönetim Sistemi:** Microsoft SQL Server
  -  **Frontend Teknolojileri:** HTML, CSS, Bootstrap (Kullanıcı arayüzü ve modallar için)
  -  **ORM:** Entity Framework CoreYazılım Mimarisi 
  -  **(MVC):** Sistem Model-View-Controller mimarisiyle tasarlanmıştır. Modeller C# tarafında veritabanı tablolarını temsil ederken, Controller yapıları (HomeController) iş mantığını ve yetkilendirmeyi yönetir. View katmanı ise kullanıcı etkileşimini sağlar.  

------------------------------------------

**6. Veri Tabanı Diyagramı (ER Yapısı) :**

<img width="1541" height="765" alt="WhatsApp Image 2026-06-05 at 10 17 07" src="https://github.com/user-attachments/assets/53eb4482-7bda-4853-8f4f-b0cdd18ee023" />


------------------------------------------

**7. Arayüz :**

**Yönetici Giriş Ekranı :**

<img width="1917" height="902" alt="image" src="https://github.com/user-attachments/assets/6d2ac4d3-6ddb-465a-8a9c-876caf3923fe" /><br>


**Yönetici Paneli :**
<img width="1918" height="912" alt="image" src="https://github.com/user-attachments/assets/b0a0571b-958f-4f8f-8603-77e1934a9f75" /><br>

------------------------------------------

**8. Projenin Yüklenmesi ve Çalıştırılması :**

  1 - Projeyi githubdan bilgisayarınıza indirin. <br>
  2 - Öncelikle SQL ile kendi bilgisayarınızı eşleştirmeniz gerekmektedir. SQL dosyasını kendi bilgisayarınıza import edin. Ardından **(appsettings.json)** dosyasını açın ve **DefaultConnection** satırına aşağıda SQL uygulamasından bir ekran görüntüsü bulunan komutu **DefaultConnection** satırına kopyalayınız.

 <img width="616" height="738" alt="image" src="https://github.com/user-attachments/assets/87585d89-d811-4fa1-9705-f3d1a2377d49" /> <br>

 <img width="1183" height="386" alt="image" src="https://github.com/user-attachments/assets/5b69890d-200b-4b56-a573-4e4884cc11fd" />


------------------------------------------

**9. Referanslar :**

  - Kocaeli Üniversitesi Bilişim Sistemleri Mühendisliği, TBL331: Veritabanı Yönetim Sistemleri Ders Notları.
  - Claude Code - Algoritma yapılandırması ve hata ayıklama asistanı.
  - Gemini AI - SQL constraint (kısıtlayıcı) çözümleri ve kod optimizasyonu.  
