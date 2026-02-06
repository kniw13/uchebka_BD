using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("donation_assignments")] // Таблица в базе
    public class DonationAssignment
    {
        [Key]
        [Column("donation_assignmentsid")] // Первичный ключ
        public int DonationAssignmentsId { get; set; }

        [Column("donationsid")] // Внешний ключ
        public int DonationsId { get; set; }

        [Column("assistance_programsid")] // Внешний ключ
        public int AssistanceProgramsId { get; set; }

        [Column("assigned_amount")]
        
        public decimal AssignedAmount { get; set; }

        [Column("assignment_date")]
        public DateTime AssignmentDate { get; set; }

        // Навигационные свойства
        [ForeignKey("DonationsId")]
        public virtual Donation Donation { get; set; }

        [ForeignKey("AssistanceProgramsId")]
        public virtual AssistanceProgram AssistanceProgram { get; set; }
    }
}