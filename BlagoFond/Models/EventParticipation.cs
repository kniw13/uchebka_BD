using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("event_participations")] // Таблица в базе
    public class EventParticipation
    {
        [Key]
        [Column("event_participationsid")] // Первичный ключ
        public int EventParticipationsId { get; set; }

        [Column("eventsid")] // Внешний ключ
        public int EventsId { get; set; }

        [Column("volunteerid")] // Внешний ключ
        public int VolunteerId { get; set; }

        [Column("participation_statusid")] // Внешний ключ
        public int ParticipationStatusId { get; set; }

        [Column("date")] 
        public DateTime RegistrationDate { get; set; }

        // Навигационные свойства
        [ForeignKey("EventsId")]
        public virtual Event Event { get; set; }

        [ForeignKey("VolunteerId")]
        public virtual Volunteer Volunteer { get; set; }

        [ForeignKey("ParticipationStatusId")]
        public virtual ParticipationStatus ParticipationStatus { get; set; }
    }
}