using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("event_types")] // Таблица в базе
    public class EventType
    {
        [Key]
        [Column("event_typesid")] // Первичный ключ
        public int EventTypesId { get; set; } // Уже правильно

        [Required]
        [Column("type_name")]
        [StringLength(100)]
        public string TypeName { get; set; }

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<Event> Events { get; set; }
    }
}