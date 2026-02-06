using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("participation_status")] // Таблица в базе
    public class ParticipationStatus
    {
        [Key]
        [Column("participation_statusid")] // Первичный ключ
        public int ParticipationStatusesId { get; set; } // Изменено на ParticipationStatusesId

        [Required]
        [Column("status_name")]
        [StringLength(50)]
        public string StatusName { get; set; }

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<EventParticipation> EventParticipations { get; set; }
    }
}