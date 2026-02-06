using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SOLO.Models
{
    [Table("Product")]
    public class Product
    {
        [Key]
        [Column("id_Product")]
        public int IdProduct { get; set; }

        [Required]
        [Column ("Name_tov")]
        [MaxLength (50)]
        public string NameTov { get; set; } = string.Empty;

        [Column ("price")]
        public float? Price { get; set; }

        [Column("id_supplier")]
        public int? IdSupplier { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; } = 0;

        [ForeignKey("IdSupplier")]
        public virtual Supplier? Supplier { get; set; }
        public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem> ();
    }
}
