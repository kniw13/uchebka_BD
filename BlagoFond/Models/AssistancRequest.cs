using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("assistance_requests")] // Таблица в базе
    public class AssistanceRequest
    {
        [Key]
        [Column("assistance_requestsid")] // Первичный ключ
        public int AssistanceRequestsId { get; set; }

        [Required]
        [Column("request_number")]
        [StringLength(50)]
        public string RequestNumber { get; set; }

        [Column("beneficiaryid")] // Внешний ключ
        public int BeneficiaryId { get; set; }

        [Column("assistance_programsid")] // Внешний ключ (правильное имя)
        public int? AssistanceProgramsId { get; set; }

        [Column("assist_typeid")] // Внешний ключ (правильное имя)
        public int AssistTypesId { get; set; }

        [Column("urgency_levelid")] // Внешний ключ (правильное имя)
        public int UrgencyLevelsId { get; set; }

        [Column("request_statusid")] // Внешний ключ (правильное имя)
        public int RequestStatusesId { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("submission_date")]
        public DateTime SubmissionDate { get; set; }

        // Навигационные свойства
        [ForeignKey("BeneficiaryId")]
        public virtual Beneficiary Beneficiary { get; set; }

        [ForeignKey("AssistanceProgramsId")]
        public virtual AssistanceProgram AssistanceProgram { get; set; }

        [ForeignKey("AssistTypesId")]
        public virtual AssistType AssistType { get; set; }

        [ForeignKey("UrgencyLevelsId")]
        public virtual UrgencyLevel UrgencyLevel { get; set; }

        [ForeignKey("RequestStatusesId")]
        public virtual RequestStatus RequestStatus { get; set; }

        public virtual List<ProvidedAssistance> ProvidedAssistances { get; set; }
    }
}