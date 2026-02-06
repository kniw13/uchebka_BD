using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("beneficiary")] // Таблица в базе
    public class Beneficiary
    {
        [Key]
        [Column("beneficiaryid")] // Первичный ключ
        public int BeneficiariesId { get; set; } // Изменено на BeneficiariesId

        [Required]
        [Column("identity_number")]
        [StringLength(50)]
        public string IdentityNumber { get; set; }

        [Required]
        [Column("first_name")]
        [StringLength(100)]
        public string FirstName { get; set; }

        [Required]
        [Column("second_name")]
        [StringLength(100)]
        public string SecondName { get; set; }

        [Column("patronymic")] // Исправлено написание
        [StringLength(100)]
        public string Patronymic { get; set; }

        [Column("birth_date")]
        public DateTime? BirthDate { get; set; }

        [Column("beneficiary_categoriesid")] // Внешний ключ
        public int BeneficiaryCategoriesId { get; set; }

        [Column("registration_date")]
        public DateTime RegistrationDate { get; set; }

        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; }

        // Навигационные свойства
        [ForeignKey("BeneficiaryCategoriesId")]
        public virtual BeneficiaryCategory BeneficiaryCategory { get; set; }

        public virtual List<BeneficiaryContact> BeneficiaryContacts { get; set; }

        public virtual List<BeneficiaryAddress> BeneficiaryAddresses { get; set; }

        public virtual List<AssistanceRequest> AssistanceRequests { get; set; }

        public virtual List<ProvidedAssistance> ProvidedAssistances { get; set; }
    }
}