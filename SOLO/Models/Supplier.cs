using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLO.Models
{
    [Table("supplier")]
    public class Supplier
    {
        [Key]
        [Column("id_supplier")]
        public int IdSupplier { get; set; }

        [Required]
        [Column("Name_sup")]
        [MaxLength(50)]
        public string NameSup { get; set; } = string.Empty;

        [Column("adress_sup")]
        [MaxLength(80)]
        public string? AdressSup { get; set; }

        [Column("number_sup")]
        [MaxLength(12)]
        public string? NumberSup { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
