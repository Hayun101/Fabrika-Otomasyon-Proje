using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("UretimEmirleri")]
    public class UretimEmri
    {
        [Key]
        public int uretim_id { get; set; }
        public int makine_id { get; set; }
        public int urun_id { get; set; }
        public int hedef_adet { get; set; }
        public int? uretilen_adet { get; set; }
        public string durum { get; set; }
        public DateTime? emir_tarihi { get; set; }
    }
}