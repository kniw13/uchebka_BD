using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("request_status")] // Таблица в базе
    public class RequestStatus
    {
        [Key]
        [Column("request_statusid")] // Первичный ключ
        public int RequestStatusesId { get; set; } // Изменено на RequestStatusesId

        [Required]
        [Column("status_name")]
        [StringLength(50)]
        public string StatusName { get; set; }

        [Column("description")]
        [StringLength(500)]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<AssistanceRequest> AssistanceRequests { get; set; }
    }
}