using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("Makineler")]
    public class Makine
    {
        [Key]
        public int makine_id { get; set; }
        public string makine_kodu { get; set; }
        public string departman { get; set; }
        public bool aktif { get; set; }
    }
}