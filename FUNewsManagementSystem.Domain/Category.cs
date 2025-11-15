using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Domain
{
    public class Category
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CategoryId { get; set; }

        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(255)]
        public string CategoryDescription { get; set; }

        public int? ParentCategoryId { get; set; }

        [Required]
        public bool IsActive { get; set; } // 1: active, 0: inactive [cite: 31]

        public virtual ICollection<NewsArticle> NewsArticles { get; set; }
    }
}
