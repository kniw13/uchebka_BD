using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("donation_types")] // Таблица в базе
    public class DonationType
    {
        [Key]
        [Column("donation_typesid")] // Первичный ключ
        public int DonationTypesId { get; set; }

        [Required]
        [Column("type_name")]
        [StringLength(100)]
        public string TypeName { get; set; }

        // Навигационное свойство
        public virtual List<Donation> Donations { get; set; }
    }
}