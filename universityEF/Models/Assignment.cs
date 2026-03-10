using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace universityEF.Models
{
    public class Assignment
    {

        public int AssignmentId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public int MaxGrade { get; set; }
        public DateTime DueDate { get; set; }

        public int CourseId { get; set; }
        public Course Course { get; set; }

        
    }
}
