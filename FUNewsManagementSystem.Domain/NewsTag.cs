using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FUNewsManagementSystem.Domain
{
    public class NewsTag
    {
        // Composite Primary Key
        public Guid NewsArticleId { get; set; }
        public int TagId { get; set; }

        [ForeignKey("NewsArticleId")]
        public virtual NewsArticle NewsArticle { get; set; }

        [ForeignKey("TagId")]
        public virtual Tag Tag { get; set; }
    }
}
