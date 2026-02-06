using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("volunteers")] // Таблица в базе
    public class Volunteer
    {
        [Key]
        [Column("volunteersid")] // Первичный ключ
        public int VolunteersId { get; set; }

        [Column("usersid")] // Внешний ключ к таблице users
        public int UsersId { get; set; }

        [Column("join_date")]
        public DateTime JoinDate { get; set; }

        [Column("emergency_contactname")]
        public string EmergencyContactName { get; set; }

        [Column("emergency_contactphone")]
        public string EmergencyContactPhone { get; set; }

        [Column("status")]
        public string Status { get; set; }

        // Навигационные свойства
        [ForeignKey("usersId")]
        public virtual User User { get; set; }

        public virtual List<EventParticipation> EventParticipations { get; set; }
    }
}