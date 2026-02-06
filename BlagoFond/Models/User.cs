using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("users")]
    public class User
    {
        [Key]
        [Column("usersid")]
        public int UsersId { get; set; }

        [Column("username")]
        public string Username { get; set; }

        // Внимание! Проверьте точное имя этого столбца
        [Column("password_hash")]
        public string PasswordHash { get; set; }

        [Column("email")]
        public string Email { get; set; }

        // Внимание! Проверьте точные имена
        [Column("user_roleid")] 
        public int UserRoleId { get; set; }

        [Column("user_statusid")] 
        public int UserStatusId { get; set; }

        [Column("created_at")] 
        public DateTime CreatedAt { get; set; }

        // Навигационные свойства
        [ForeignKey("UserRoleId")]
        public virtual UserRole UserRole { get; set; }
        public virtual UserStatus UserStatus { get; set; }
        public virtual UserProfile UserProfile { get; set; }
        public virtual List<ProgramCoordinator> ProgramCoordinators { get; set; }
        public virtual List<Donation> Donations { get; set; }
        public virtual List<Donation> RecordedDonations { get; set; }
        public virtual List<ProvidedAssistance> ProvidedAssistances { get; set; }
        public virtual Volunteer Volunteer { get; set; }
        public virtual List<Event> Events { get; set; }
    }
}