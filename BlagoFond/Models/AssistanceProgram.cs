using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("assistance_programs")] // Все в нижнем регистре
    public class AssistanceProgram
    {
        [Key]
        [Column("assistance_programsid")] // В нижнем регистре
        public int AssistanceProgramsId { get; set; }

        [Required]
        [Column("program_code")]
        [StringLength(50)]
        public string ProgramCode { get; set; }

        [Required]
        [Column("program_name")]
        [StringLength(200)]
        public string ProgramName { get; set; }

        [Column("description")]
        [StringLength(1000)]
        public string Description { get; set; }

        [Column("start_date")]
        public DateTime StartDate { get; set; }

        [Column("end_date")]
        public DateTime? EndDate { get; set; }

        [Column("budget")]
        
        public decimal Budget { get; set; }

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("status")]
        [StringLength(50)]
        public string Status { get; set; }

        // Навигационные свойства
        public virtual List<ProgramCoordinator> ProgramCoordinators { get; set; }
        public virtual List<AssistanceRequest> AssistanceRequests { get; set; }
        public virtual List<DonationAssignment> DonationAssignments { get; set; }
        public virtual List<ProvidedAssistance> ProvidedAssistances { get; set; }
    }
}