using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLO.Models
{
        [Table("employees")]
        public class Employee
        {
            [Key]
            [Column("id_employees")]
            public int IdEmployees { get; set; }

            [Required]
            [Column("FIO")]
            [MaxLength(45)]
            public string FIO { get; set; } = string.Empty;

            [Column("expirience")]
            [MaxLength(45)]
            public string? Expirience { get; set; }

            [Column("number_emp")]
            [MaxLength(12)]
            public string? NumberEmp { get; set; }
            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        }
    }
