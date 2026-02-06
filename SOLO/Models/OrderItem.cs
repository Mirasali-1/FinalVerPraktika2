using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SOLO.Models
{
        [Table("order_items")]
        public class OrderItem
        {
            [Key]
            [Column("id")]
            public int Id { get; set; }

            [Column("id_order")]
            public int IdOrder { get; set; }

            [Column("id_Product")]
            public int IdProduct { get; set; }

            [Column("quantity")]
            public int Quantity { get; set; } = 1;

            [ForeignKey("IdOrder")]
            public virtual Order? Order { get; set; }

            [ForeignKey("IdProduct")]
            public virtual Product? Product { get; set; }
        }
    }

