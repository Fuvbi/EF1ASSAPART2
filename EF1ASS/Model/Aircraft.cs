using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext.Model
{
    [Table("Aircraft")]
    public class Aircraft
    {
        [Key]
        public int Id { get; set; }

        public int Capacity { get; set; }

        [MaxLength(50)]
        public string Model { get; set; }

        [MaxLength(100)]
        public string? Maj_pilot { get; set; }

        [MaxLength(100)]
        public string? Assistant { get; set; }

        [MaxLength(100)]
        public string? Host1 { get; set; }

        [MaxLength(100)]
        public string? Host2 { get; set; }

        public int AL_Id { get; set; }
    }
}
