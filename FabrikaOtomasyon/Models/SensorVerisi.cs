using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FabrikaOtomasyon.Models
{
    [Table("SensorVerileri")]
    public class SensorVerisi
    {
        [Key]
        public int sensor_id { get; set; }
        public int? makine_id { get; set; }
        public decimal? sicaklik { get; set; }
        public decimal? basinc { get; set; }
        public DateTime? zaman { get; set; }
    }
}