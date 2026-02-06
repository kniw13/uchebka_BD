using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("event_status")] // Таблица в базе
    public class EventStatus
    {
        [Key]
        [Column("event_statusid")] // Первичный ключ
        public int EventStatusesId { get; set; } // Изменено на EventStatusesId

        [Required]
        [Column("status_name")]
        [StringLength(50)]
        public string StatusName { get; set; }

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<Event> Events { get; set; }
    }
}