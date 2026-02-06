using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("events")] // Таблица в базе
    public class Event
    {
        [Key]
        [Column("eventsid")] // Первичный ключ
        public int EventsId { get; set; }

        [Required]
        [Column("event_number")]
        [StringLength(50)]
        public string EventNumber { get; set; }

        [Column("event_typesid")] // Внешний ключ
        public int EventTypesId { get; set; }

        [Column("event_statusid")] // Внешний ключ (возможно eventstatusesid)
        public int EventStatusId { get; set; }

        [Required]
        [Column("event_name")]
        [StringLength(200)]
        public string EventName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        [Column("start")]
        public DateTime StartDate { get; set; }

        [Column("end_date")]
        public DateTime EndDate { get; set; }

        [Column("location")]
        [StringLength(500)]
        public string Location { get; set; }

        [Column("usersid")] // Внешний ключ
        public int UsersId { get; set; }

        // Навигационные свойства
        [ForeignKey("EventTypesId")]
        public virtual EventType EventType { get; set; }

        [ForeignKey("EventStatusId")]
        public virtual EventStatus EventStatus { get; set; }

        [ForeignKey("UsersId")]
        public virtual User User { get; set; }

        public virtual List<EventParticipation> EventParticipations { get; set; }
    }
}