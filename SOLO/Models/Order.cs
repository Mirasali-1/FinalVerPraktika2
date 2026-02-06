using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLO.Models
{
        [Table("order")]
        public class Order
        {
            [Key]
            [Column("id_order")]
            public int IdOrder { get; set; }

            [Column("Code")]
            [MaxLength(45)]
            public string? Code { get; set; }

            [Column("id_employees")]
            public int? IdEmployees { get; set; }

            [Column("id_buyers")]
            public int? IdBuyers { get; set; }

            [Column("status")]
            [MaxLength(50)]
            public string Status { get; set; } = "В обработке";

            [Column("description")]
            [MaxLength(500)]
            public string? Description { get; set; }

            [ForeignKey("IdEmployees")]
            public virtual Employee? Employee { get; set; }

            [ForeignKey("IdBuyers")]
            public virtual Buyer? Buyer { get; set; }

            public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
        }
    }
