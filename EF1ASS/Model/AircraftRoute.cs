using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext.Model
{
    internal class AircraftRoute
    {
        [Key]
        public int AC_Id { get; set; }

        public int Route_Id { get; set; }

        public DateTime Departure { get; set; }

        [Column("Num_Of_Pass")]
        public int NumberOfPassengers { get; set; }

        public decimal Price { get; set; }

        public DateTime Arrival { get; set; }
    }
}
