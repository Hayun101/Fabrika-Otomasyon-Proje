using FabrikaOtomasyon.Data;
using FabrikaOtomasyon.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace FabrikaOtomasyon.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string ad, string soyad, string sifre)
        {
            var user = _context.Calisanlar.FirstOrDefault(c =>
                c.calisan_adi == ad &&
                c.calisan_soyad == soyad &&
                c.sifre == sifre);

            if (user != null)
            {
                if (user.rol.ToLower() == "yönetici" || user.rol.ToLower() == "yonetici")
                {
                    return RedirectToAction("Index");
                }
                else
                {
                    ViewBag.Hata = "Giriş Başarısız: Sadece 'Yönetici' yetkisi olanlar panele girebilir!";
                    return View();
                }
            }

            ViewBag.Hata = "Giriş Başarısız: Ad, Soyad veya Şifre hatalı!";
            return View();
        }


        public IActionResult Index()
        {
            ViewBag.AktifMakineSayisi = _context.Makineler.Count(m => m.aktif == true);
            ViewBag.CozulmemisAlarmSayisi = _context.Alarmlar.Count(a => a.cozuldu == false || a.cozuldu == null);
            ViewBag.TamamlananUretimSayisi = _context.UretimEmirleri.Count(u => u.durum == "Tamamlandı");
            ViewBag.ToplamSensorVerisi = _context.SensorVerileri.Count();

            ViewBag.MakinelerListesi = _context.Makineler.ToList();
            ViewBag.CalisanlarListesi = _context.Calisanlar.ToList();
            ViewBag.AlarmlarListesi = _context.Alarmlar.OrderByDescending(a => a.zaman).ToList();
            ViewBag.UretimEmirleriListesi = _context.UretimEmirleri.ToList();
            ViewBag.VardiyalarListesi = _context.Vardiyalar.ToList();
            ViewBag.BakimGecmisiListesi = _context.BakimGecmisleri.ToList();
            ViewBag.SensorVerileriListesi = _context.SensorVerileri.ToList();
            ViewBag.SistemLoglariListesi = _context.SistemLoglari.ToList();

            ViewBag.UrunlerListesi = _context.Urunler.ToList();

            return View();
        }

        // DELETE İŞLEMLERİ

        public IActionResult DeleteMakine(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM Makineler WHERE makine_id = {0}", id);
            return Ok();
        }

        // İlişkisel verileri (Foreign Key) bypass ederek güvenli Silme Fonksiyonu Geminiden yararlanılmıştır.
        public IActionResult DeleteCalisan(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM Vardiyalar WHERE calisan_id = {0}", id);
            _context.Database.ExecuteSqlRaw("DELETE FROM Calisanlar WHERE calisan_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteAlarm(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM Alarmlar WHERE alarm_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteUretimEmri(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM UretimEmirleri WHERE uretim_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteVardiya(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM Vardiyalar WHERE vardiya_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteBakimGecmisi(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM BakimGecmisi WHERE bakim_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteSensorVerisi(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM SensorVerileri WHERE sensor_id = {0}", id);
            return Ok();
        }

        public IActionResult DeleteLog(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM IslemLoglari WHERE LogID = {0}", id);
            return Ok();
        }

        // İlişkisel verileri (Foreign Key) bypass ederek güvenli Silme Fonksiyonu Geminiden yararlanılmıştır.
        public IActionResult DeleteUrun(int id)
        {
            _context.Database.ExecuteSqlRaw("DELETE FROM UretimEmirleri WHERE urun_id = {0}", id);
            _context.Database.ExecuteSqlRaw("DELETE FROM Urunler WHERE urun_id = {0}", id);
            return Ok();
        }

        // INSERT İŞLEMLERİ

        [HttpPost]
        public IActionResult AddMakine([FromForm] Makine data)
        {
            data.aktif = Request.Form["aktif"] == "true";
            _context.Makineler.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddCalisan([FromForm] Calisan data)
        {
            _context.Calisanlar.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddAlarm([FromForm] Alarm data)
        {
            data.zaman = DateTime.Now;
            data.cozuldu = Request.Form["cozuldu"] == "true";
            _context.Alarmlar.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddUretimEmri([FromForm] UretimEmri data)
        {
            data.emir_tarihi = DateTime.Now;
            if (data.durum == null) data.durum = "Beklemede";
            _context.UretimEmirleri.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddUrun([FromForm] Urun data)
        {
            _context.Urunler.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddVardiya([FromForm] Vardiya data)
        {
            _context.Vardiyalar.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddBakim([FromForm] BakimGecmisi data)
        {
            _context.BakimGecmisleri.Add(data); _context.SaveChanges(); return Ok();
        }

        [HttpPost]
        public IActionResult AddSensor([FromForm] SensorVerisi data)
        {
            data.zaman = DateTime.Now;
            _context.SensorVerileri.Add(data); _context.SaveChanges(); return Ok();
        }

        // UPDATE İŞLEMLERİ

        [HttpPost]
        public IActionResult UpdateMakine([FromForm] Makine data)
        {
            var item = _context.Makineler.Find(data.makine_id);
            if (item != null)
            {
                item.makine_kodu = data.makine_kodu;
                item.departman = data.departman;
                item.aktif = Request.Form["aktif"] == "true";
                _context.SaveChanges();
            }
            return Ok();

        }

        [HttpPost]
        public IActionResult UpdateCalisan([FromForm] Calisan data)
        {
            var item = _context.Calisanlar.Find(data.calisan_id);
            if (item != null)
            {
    
                item.calisan_adi = data.calisan_adi;
                item.calisan_soyad = data.calisan_soyad;
                item.rol = data.rol;

                if (!string.IsNullOrWhiteSpace(data.sifre))
                {
                    item.sifre = data.sifre.Trim();
                }

                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateAlarm([FromForm] Alarm data)
        {
            var item = _context.Alarmlar.Find(data.alarm_id);
            if (item != null)
            {
                item.makine_id = data.makine_id;
                item.hata_kodu = data.hata_kodu;
                item.cozuldu = Request.Form["cozuldu"] == "true";
                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateUretimEmri([FromForm] UretimEmri data)
        {
            var item = _context.UretimEmirleri.Find(data.uretim_id);
            if (item != null)
            {
                item.makine_id = data.makine_id;
                item.urun_id = data.urun_id;
                item.hedef_adet = data.hedef_adet;
                item.uretilen_adet = data.uretilen_adet;
                item.durum = data.durum;
                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateUrun([FromForm] Urun data)
        {
            var item = _context.Urunler.Find(data.urun_id);
            if (item != null)
            {
                item.urun_kodu = data.urun_kodu;
                item.urun_adi = data.urun_adi;
                item.birim_agirlik = data.birim_agirlik;
                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateVardiya([FromForm] Vardiya data)
        {
            var item = _context.Vardiyalar.Find(data.vardiya_id);
            if (item != null)
            {
                item.calisan_id = data.calisan_id;
                item.baslangic_saat = data.baslangic_saat;
                item.bitis_saat = data.bitis_saat;
                item.vardiya_tarihi = data.vardiya_tarihi;
                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateBakim([FromForm] BakimGecmisi data)
        {
            var item = _context.BakimGecmisleri.Find(data.bakim_id);
            if (item != null)
            {
                item.makine_id = data.makine_id;
                item.bakim_tarihi = data.bakim_tarihi;
                item.bakim_turu = data.bakim_turu;
                item.aciklama = data.aciklama;
                _context.SaveChanges();
            }
            return Ok();
        }

        [HttpPost]
        public IActionResult UpdateSensor([FromForm] SensorVerisi data)
        {
            var item = _context.SensorVerileri.Find(data.sensor_id);
            if (item != null)
            {
                item.makine_id = data.makine_id;
                item.sicaklik = data.sicaklik;
                item.basinc = data.basinc;
                _context.SaveChanges();
            }
            return Ok();
        }
    }
}