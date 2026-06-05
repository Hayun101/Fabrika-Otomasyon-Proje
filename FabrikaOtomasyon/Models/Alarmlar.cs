using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("Alarmlar")]
    public class Alarm
    {
        [Key]
        public int alarm_id { get; set; }
        public int? makine_id { get; set; }
        public string hata_kodu { get; set; }
        public DateTime? zaman { get; set; }
        public bool? cozuldu { get; set; }
    }
}