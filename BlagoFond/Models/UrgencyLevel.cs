using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("urgency_level")] // Таблица в базе
    public class UrgencyLevel
    {
        [Key]
        [Column("urgency_levelid")] // Первичный ключ
        public int UrgencyLevelsId { get; set; } // Изменено на UrgencyLevelsId

        [Required]
        [Column("level_name")]
        [StringLength(50)]
        public string LevelName { get; set; }

        [Column("priority_weight")]
        public int PriorityWeight { get; set; }

        // Навигационное свойство
        public virtual List<AssistanceRequest> AssistanceRequests { get; set; }
    }
}