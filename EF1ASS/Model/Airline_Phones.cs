using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext.Model
{
    internal class Airline_Phones
    {
        [Key]
        [Column(Order = 1)]
        public int AL_Id { get; set; }

        [MaxLength(20)]
        public string? Phones { get; set; }
    }
}
