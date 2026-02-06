using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("beneficiary_contacts")] // Таблица в базе
    public class BeneficiaryContact
    {
        [Key]
        [Column("beneficiary_contactsid")] // Первичный ключ
        public int BeneficiaryContactsId { get; set; }

        [Required]
        [Column("contact_type")]
        [StringLength(50)]
        public string ContactType { get; set; }

        [Column("beneficiaryid")] // Внешний ключ
        public int BeneficiaryId { get; set; }

        [Required]
        [Column("contact_value")]
        [StringLength(200)]
        public string ContactValue { get; set; }

        // Навигационное свойство
        [ForeignKey("BeneficiaryId")]
        public virtual Beneficiary Beneficiary { get; set; }
    }
}