using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SOLO.Models
{
        [Table("Buyers")]
        public class Buyer
        {
            [Key]
            [Column("id_buyers")]
            public int IdBuyers { get; set; }

            [Required]
            [Column("Buyer_name")]
            [MaxLength(45)]
            public string BuyerName { get; set; } = string.Empty;

            [Column("number_buy")]
            [MaxLength(12)]
            public string? NumberBuy { get; set; }

            [Column("adress_buy")]
            [MaxLength(45)]
            public string? AdressBuy { get; set; }

            public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
        }
    }

