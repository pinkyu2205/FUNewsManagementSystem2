using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Domain
{
    public class Tag
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int TagId { get; set; }

        [Required]
        [StringLength(100)]
        public string TagName { get; set; }

        [StringLength(255)]
        public string Note { get; set; }

        // Navigation property for many-to-many
        public virtual ICollection<NewsTag> NewsTags { get; set; }
    }
}
