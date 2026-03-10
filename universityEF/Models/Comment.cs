using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace universityEF.Models
{
    public class Comment
    {

        public int CommentId { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }

        // Foreign key to the Assignment table
        public int AssignmentId { get; set; }
        public int UserId { get; set; }
        public User User { get; set; }
    }
}
