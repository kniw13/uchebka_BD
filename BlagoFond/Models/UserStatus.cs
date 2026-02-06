using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("user_status")] // Таблица скорее всего называется так
    public class UserStatus
    {
        [Key]
        [Column("user_statusid")] 
        public int UserStatusesId { get; set; } 

        [Column("status_name")]
        public string StatusName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<User> Users { get; set; }
    }
}