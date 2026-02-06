using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("provided_assistance")] // Таблица в базе
    public class ProvidedAssistance
    {
        [Key]
        [Column("provided_assistanceid")] // Первичный ключ
        public int ProvidedAssistancesId { get; set; } // Изменено на ProvidedAssistancesId

        [Required]
        [Column("assist_number")]
        [StringLength(50)]
        public string AssistNumber { get; set; }

        [Column("assistance_requestsid")] // Внешний ключ
        public int? AssistanceRequestsId { get; set; }

        [Column("beneficiaryid")] // Внешний ключ
        public int BeneficiaryId { get; set; }

        [Column("assistance_programsid")] // Внешний ключ
        public int AssistanceProgramsId { get; set; }

        [Column("assist_typesid")] // Внешний ключ (правильное имя)
        public int AssistTypesId { get; set; }

        [Column("date")]
        public DateTime Date { get; set; }

        [Column("amount")]
        
        public decimal Amount { get; set; }

        [Column("usersid")] // Внешний ключ
        public int UsersId { get; set; }

        // Навигационные свойства
        [ForeignKey("AssistanceRequestsId")]
        public virtual AssistanceRequest AssistanceRequest { get; set; }

        [ForeignKey("BeneficiaryId")]
        public virtual Beneficiary Beneficiary { get; set; }

        [ForeignKey("AssistanceProgramsId")]
        public virtual AssistanceProgram AssistanceProgram { get; set; }

        [ForeignKey("AssistTypesId")]
        public virtual AssistType AssistType { get; set; }

        [ForeignKey("UsersId")]
        public virtual User User { get; set; }
    }
}