using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("beneficiary_address")] // Таблица в базе
    public class BeneficiaryAddress
    {
        [Key]
        [Column("beneficiary_addressid")] // Первичный ключ
        public int BeneficiaryAddressesId { get; set; } // Изменено на BeneficiaryAddressesId

        [Required]
        [Column("address_name")]
        [StringLength(200)]
        public string AddressName { get; set; }

        [Required]
        [Column("city")]
        [StringLength(100)]
        public string City { get; set; }

        [Column("beneficiaryid")] // Внешний ключ
        public int BeneficiaryId { get; set; }

        // Навигационное свойство
        [ForeignKey("BeneficiaryId")]
        public virtual Beneficiary Beneficiary { get; set; }
    }
}