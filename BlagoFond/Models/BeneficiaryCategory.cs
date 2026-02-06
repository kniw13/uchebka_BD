using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BlagoFond.Models
{
    [Table("beneficiary_categories")] // Таблица в базе
    public class BeneficiaryCategory
    {
        [Key]
        [Column("beneficiary_categoriesid")] // Первичный ключ
        public int BeneficiaryCategoriesId { get; set; }

        [Required]
        [Column("category_name")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [Column("priority_level")]
        public int PriorityLevel { get; set; }

        // Навигационное свойство
        public virtual List<Beneficiary> Beneficiaries { get; set; }
    }
}