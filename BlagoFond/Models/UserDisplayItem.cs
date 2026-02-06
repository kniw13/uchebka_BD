using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlagoFond.Models
{
    public class UserDisplayItem
    {
        public int UsersId { get; set; }
        public string Email { get; set; }
        public DateTime CreatedAt { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string Patronymic { get; set; }
        public string Phone { get; set; }
        public string RoleName { get; set; }
    }
}
