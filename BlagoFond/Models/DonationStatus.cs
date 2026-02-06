using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("donation_status")]
    public class DonationStatus
    {
        [Key]
        [Column("donation_statusid")] // Столбец в БД
        public int DonationStatusId { get; set; } // ← ЗАГЛАВНАЯ D для консистентности

        [Required]
        [Column("status_name")]
        [StringLength(50)]
        public string StatusName { get; set; }

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; }

        public virtual List<Donation> Donations { get; set; }
    }
}