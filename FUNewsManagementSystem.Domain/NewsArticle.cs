using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Domain
{
    public class NewsArticle
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public Guid NewsArticleId { get; set; } // Dùng Guid vì đây là khóa chính

        [Required]
        [StringLength(255)]
        public string NewsTitle { get; set; }

        [StringLength(500)]
        public string Headline { get; set; }

        [Required]
        public DateTime CreatedDate { get; set; }

        [Required]
        public string NewsContent { get; set; }

        [StringLength(255)]
        public string NewsSource { get; set; }

        [Required]
        public int CategoryId { get; set; }

        [Required]
        public bool NewsStatus { get; set; } // 1: active, 0: inactive [cite: 30]

        [Required]
        public int CreatedById { get; set; }

        public int? UpdatedById { get; set; }

        public DateTime? ModifiedDate { get; set; }

        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        [ForeignKey("CreatedById")]
        public virtual SystemAccount CreatedBy { get; set; }

        // Navigation property for many-to-many
        public virtual ICollection<NewsTag> NewsTags { get; set; }
    }
}
