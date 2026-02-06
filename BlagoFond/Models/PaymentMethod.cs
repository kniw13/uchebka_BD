using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("payment_methods")]
    public class PaymentMethod
    {
        [Key]
        [Column("payment_methodsid")] // В базе paymentmethodsid
        public int paymentmethodId { get; set; } // В модели PaymentMethodId

        [Required]
        [Column("method_name")]
        [StringLength(100)]
        public string MethodName { get; set; }

        public virtual List<Donation> Donations { get; set; }
    }
}