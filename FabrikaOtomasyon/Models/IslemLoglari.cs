using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("IslemLoglari")]
    public class SistemLogu
    {
        [Key]
        public int LogID { get; set; }
        public string TabloAdi { get; set; }
        public string IslemTipi { get; set; }
        public DateTime IslemTarihi { get; set; }
    }
}