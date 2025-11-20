using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext.Model
{
    [Table("Airline")]
    public class Airline
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; }

        [MaxLength(200)]
        public string Address { get; set; }

        [Column("Cont_person")]
        [MaxLength(100)]
        public string ContactPerson { get; set; }
    }
}
