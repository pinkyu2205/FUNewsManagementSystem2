using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Domain
{
    public class SystemAccount
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int AccountId { get; set; }

        [Required]
        [StringLength(100)]
        public string AccountName { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string AccountEmail { get; set; }

        [Required]
        [StringLength(100)]
        public string AccountPassword { get; set; }

        [Required]
        public int AccountRole { get; set; } // 1: Staff, 2: Lecturer [cite: 29]

        public virtual ICollection<NewsArticle> NewsArticles { get; set; }
    }
}
