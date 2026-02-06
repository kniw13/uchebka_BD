using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("program_coordinators")] // Таблица в базе
    public class ProgramCoordinator
    {
        [Key]
        [Column("program_coordinatorsid")] // Первичный ключ
        public int ProgramCoordinatorsId { get; set; }

        [Column("usersid")] // Внешний ключ
        public int UsersId { get; set; }

        [Column("assistance_programsid")] // Внешний ключ
        public int AssistanceProgramsId { get; set; }

        [Column("assigned_date")]
        public DateTime AssignedDate { get; set; }

        [Column("is_active")]
        public bool IsActive { get; set; }

        // Навигационные свойства
        [ForeignKey("UsersId")]
        public virtual User User { get; set; }

        [ForeignKey("AssistanceProgramsId")]
        public virtual AssistanceProgram AssistanceProgram { get; set; }
    }
}