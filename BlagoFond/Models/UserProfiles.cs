using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("user_profiles")] // Таблица в базе
    public class UserProfile
    {
        [Key]
        [Column("user_profilesid")]
        public int UserProfilesId { get; set; }

        [Column("usersid")] // Это внешний ключ к User
        public int UsersId { get; set; }

        [Column("first_name")]
        public string FirstName { get; set; }

        [Column("second_name")]
        public string SecondName { get; set; }

        [Column("patronimyc")]
        public string Patronymic { get; set; }
        [Column("birth_date")]
        public DateTime BirthDate { get; set; }

        [Column("phone")]
        public string Phone { get; set; }

        // Навигационное свойство
        [ForeignKey("UsersId")]
        public virtual User User { get; set; }
    }
}