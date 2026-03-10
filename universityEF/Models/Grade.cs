using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace universityEF.Models
{
    public class Grade
    {

        public int GradeId { get; set; }
        public int Score { get; set; }

        public int AssignmentId { get; set; }
        public Assignment Assignment { get; set; }

        // Foreign key to the User table for the student
        public int StudentId { get; set; }
        public User Student { get; set; }

    }
}
