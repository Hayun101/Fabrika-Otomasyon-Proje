using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("Calisanlar")]
    public class Calisan
    {
        [Key]
        public int calisan_id { get; set; }

        public string calisan_adi { get; set; }

        public string calisan_soyad { get; set; }

        public string? rol { get; set; }

        public string? sifre { get; set; }
    }
}