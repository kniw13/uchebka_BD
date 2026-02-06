using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("user_roles")] // или "user_roles"
    public class UserRole
    {
        [Key]
        [Column("user_roleid")] // Скорее всего так называется столбец в базе
        public int UserRolesId { get; set; } // Измените имя свойства на UserRolesId

        [Column("role_name")]
        public string RoleName { get; set; }

        [Column("description")]
        public string Description { get; set; }

        // Навигационное свойство
        public virtual List<User> Users { get; set; }
    }
}