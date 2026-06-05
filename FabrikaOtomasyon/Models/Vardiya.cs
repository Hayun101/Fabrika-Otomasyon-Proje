using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("Vardiyalar")]
    public class Vardiya
    {
        [Key]
        public int vardiya_id { get; set; }
        public int calisan_id { get; set; }
        public DateTime vardiya_tarihi { get; set; }
        public TimeSpan baslangic_saat { get; set; }
        public TimeSpan bitis_saat { get; set; }
    }
}