using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EF1ASS.DatebaseContext.Model
{
    internal class EmpQualification
    {
        [Key]
        [Column(Order = 1)]
        public int Emp_Id { get; set; }

        
        [MaxLength(100)]
        public string Qualifications { get; set; }
    }
}
