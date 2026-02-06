using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("assist_type")] // Таблица в базе
    public class AssistType
    {
        [Key]
        [Column("assist_typeid")] // Первичный ключ
        public int AssistTypesId { get; set; } // Изменено на AssistTypesId

        [Required]
        [Column("type_name")]
        [StringLength(100)]
        public string TypeName { get; set; }

        [Column("category")]
        [StringLength(50)]
        public string Category { get; set; }

        // Навигационные свойства
        public virtual List<AssistanceRequest> AssistanceRequests { get; set; }
        public virtual List<ProvidedAssistance> ProvidedAssistances { get; set; }
    }
}