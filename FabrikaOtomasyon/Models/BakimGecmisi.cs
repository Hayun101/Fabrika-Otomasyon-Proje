using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("BakimGecmisi")]
    public class BakimGecmisi
    {
        [Key]
        public int bakim_id { get; set; }
        public int makine_id { get; set; }
        public DateTime? bakim_tarihi { get; set; }
        public string? bakim_turu { get; set; }

        public string? aciklama { get; set; }
    }
}