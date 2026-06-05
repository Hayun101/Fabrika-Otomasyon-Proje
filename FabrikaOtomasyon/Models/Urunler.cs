using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("Urunler")]
    public class Urun
    {
        [Key]
        public int urun_id { get; set; }
        public string urun_adi { get; set; }
        public string urun_kodu { get; set; }
        public decimal? birim_agirlik { get; set; }
    }
}