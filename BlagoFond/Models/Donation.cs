using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("donations")] // Таблица в базе
    public class Donation
    {
        [Key]
        [Column("donationsid")] // Первичный ключ
        public int DonationsId { get; set; }

        [Required]
        [Column("donation_number")]
        [StringLength(50)]
        public string DonationNumber { get; set; }

        [Column("usersid")] // Внешний ключ (донор, может быть null для анонимных пожертвований)
        public int? UsersId { get; set; }

        [Column("donation_typesid")] // Внешний ключ (правильное имя)
        public int DonationTypesId { get; set; }

        [Column("payment_methodid")] // Внешний ключ (может быть null)
        public int? PaymentMethodId { get; set; }

        [Column("donation_statusid")] // Внешний ключ в таблице donations
        public int DonationStatusId { get; set; }

        // Навигационное свойство: связь с DonationStatus
        [ForeignKey("DonationStatusId")]
        public virtual DonationStatus DonationStatus { get; set; }

        [Column("amount")]
        
        public decimal? Amount { get; set; }

        [Column("donation_date")]
        public DateTime DonationDate { get; set; }

        [Column("recorded_by")] 
        public int RecordedBy { get; set; }

        // Навигационные свойства
        [ForeignKey("UsersId")]
        public virtual User Donor { get; set; }

        [ForeignKey("DonationTypesId")]
        public virtual DonationType DonationType { get; set; }

        [ForeignKey("PaymentMethodId")]
        public virtual PaymentMethod PaymentMethod { get; set; }

        [ForeignKey("RecordedBy")]
        public virtual User RecordedByUser { get; set; }

        public virtual List<DonationAssignment> DonationAssignments { get; set; }
    }
}